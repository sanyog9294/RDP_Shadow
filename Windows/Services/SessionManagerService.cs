using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using RDPShadow.Models;
using RDPShadow.Native;

namespace RDPShadow.Services
{
    public class SessionManagerService
    {
        public event Action<string> OnLog;

        private void Log(string message)
        {
            OnLog?.Invoke($"[{DateTime.Now:HH:mm:ss}] {message}");
        }

        private static string GetSystemExecutablePath(string exeName)
        {
            string system32 = Environment.GetFolderPath(Environment.SpecialFolder.System);
            string fullPath = Path.Combine(system32, exeName);
            return File.Exists(fullPath) ? fullPath : exeName;
        }

        private static string SanitizeHost(string host)
        {
            if (string.IsNullOrWhiteSpace(host)) return Environment.MachineName;
            var clean = host.Trim();
            // Disallow characters that could be used for argument injection
            clean = Regex.Replace(clean, @"[^a-zA-Z0-9_\-\.:]", "");
            return string.IsNullOrEmpty(clean) ? Environment.MachineName : clean;
        }

        public bool IsLocalServer(string serverHost)
        {
            if (string.IsNullOrWhiteSpace(serverHost)) return true;
            serverHost = serverHost.Trim();
            return serverHost.Equals("localhost", StringComparison.OrdinalIgnoreCase) ||
                   serverHost.Equals("127.0.0.1", StringComparison.OrdinalIgnoreCase) ||
                   serverHost.Equals(".", StringComparison.OrdinalIgnoreCase) ||
                   serverHost.Equals(Environment.MachineName, StringComparison.OrdinalIgnoreCase);
        }

        public List<RemoteSession> GetSessions(string serverHost)
        {
            List<RemoteSession> sessions = new List<RemoteSession>();
            bool isLocal = IsLocalServer(serverHost);
            string hostTarget = isLocal ? Environment.MachineName : serverHost.Trim();

            Log($"Querying sessions for target: {(isLocal ? "Local Machine (" + hostTarget + ")" : hostTarget)} via WTS API...");

            IntPtr hServer = IntPtr.Zero;
            bool openedServer = false;

            try
            {
                if (isLocal)
                {
                    hServer = WtsApi32.WTS_CURRENT_SERVER_HANDLE;
                }
                else
                {
                    hServer = WtsApi32.WTSOpenServer(hostTarget);
                    openedServer = true;
                }

                IntPtr sessionInfoPtr = IntPtr.Zero;
                int count = 0;

                if (WtsApi32.WTSEnumerateSessions(hServer, 0, 1, ref sessionInfoPtr, ref count) && sessionInfoPtr != IntPtr.Zero)
                {
                    try
                    {
                        int structSize = Marshal.SizeOf(typeof(WtsApi32.WTS_SESSION_INFO));
                        long current = sessionInfoPtr.ToInt64();

                        for (int i = 0; i < count; i++)
                        {
                            var info = (WtsApi32.WTS_SESSION_INFO)Marshal.PtrToStructure(new IntPtr(current), typeof(WtsApi32.WTS_SESSION_INFO));
                            current += structSize;

                            string winStationName = Marshal.PtrToStringUni(info.pWinStationName) ?? string.Empty;
                            string userName = WtsApi32.QuerySessionString(hServer, info.SessionId, WTS_INFO_CLASS.WTSUserName);
                            string domainName = WtsApi32.QuerySessionString(hServer, info.SessionId, WTS_INFO_CLASS.WTSDomainName);
                            string clientName = WtsApi32.QuerySessionString(hServer, info.SessionId, WTS_INFO_CLASS.WTSClientName);
                            string clientIp = WtsApi32.QueryClientIp(hServer, info.SessionId);

                            var session = new RemoteSession
                            {
                                SessionId = info.SessionId,
                                ServerHost = hostTarget,
                                WinStationName = winStationName,
                                UserName = userName,
                                DomainName = domainName,
                                ClientName = clientName,
                                ClientIp = clientIp,
                                ConnectState = info.State
                            };

                            sessions.Add(session);
                        }

                        Log($"Successfully enumerated {sessions.Count} sessions via native WTS API.");
                        return sessions;
                    }
                    finally
                    {
                        WtsApi32.WTSFreeMemory(sessionInfoPtr);
                    }
                }
                else
                {
                    int errorCode = Marshal.GetLastWin32Error();
                    Log($"WTS API returned error {errorCode}. Attempting fallback via quser / query session...");
                }
            }
            catch (Exception ex)
            {
                Log($"Native WTS API exception: {ex.Message}. Attempting fallback via CLI...");
            }
            finally
            {
                if (openedServer && hServer != IntPtr.Zero)
                {
                    WtsApi32.WTSCloseServer(hServer);
                }
            }

            // Fallback via quser / query session
            sessions = GetSessionsViaCliFallback(hostTarget);
            return sessions;
        }

        private List<RemoteSession> GetSessionsViaCliFallback(string targetHost)
        {
            List<RemoteSession> results = new List<RemoteSession>();
            try
            {
                string safeHost = SanitizeHost(targetHost);
                string quserPath = GetSystemExecutablePath("quser.exe");
                Log($"Executing CLI fallback: \"{quserPath}\" /server:{safeHost} ...");
                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = quserPath,
                    Arguments = $"/server:{safeHost}",
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using (Process process = Process.Start(psi))
                {
                    string output = process.StandardOutput.ReadToEnd();
                    string error = process.StandardError.ReadToEnd();
                    process.WaitForExit(8000);

                    if (!string.IsNullOrWhiteSpace(output))
                    {
                        var lines = output.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                        for (int i = 1; i < lines.Length; i++)
                        {
                            var line = lines[i];
                            // Format: USERNAME SESSIONNAME ID STATE IDLE TIME LOGON TIME
                            // e.g. ">administrator console 1 Active none 10/17/2026 12:30 PM"
                            var cleanLine = line.TrimStart('>', ' ').Trim();
                            var tokens = Regex.Split(cleanLine, @"\s+");

                            if (tokens.Length >= 3)
                            {
                                string userName = tokens[0];
                                string winStation = "";
                                int sessionId = -1;
                                string stateStr = "";

                                if (int.TryParse(tokens[1], out int id1))
                                {
                                    // SessionName was empty (disconnected session)
                                    sessionId = id1;
                                    stateStr = tokens.Length > 2 ? tokens[2] : "Disc";
                                }
                                else if (tokens.Length >= 3 && int.TryParse(tokens[2], out int id2))
                                {
                                    winStation = tokens[1];
                                    sessionId = id2;
                                    stateStr = tokens.Length > 3 ? tokens[3] : "Active";
                                }

                                if (sessionId >= 0)
                                {
                                    WTS_CONNECTSTATE_CLASS state = WTS_CONNECTSTATE_CLASS.WTSActive;
                                    if (stateStr.IndexOf("Disc", StringComparison.OrdinalIgnoreCase) >= 0)
                                        state = WTS_CONNECTSTATE_CLASS.WTSDisconnected;
                                    else if (stateStr.IndexOf("Conn", StringComparison.OrdinalIgnoreCase) >= 0)
                                        state = WTS_CONNECTSTATE_CLASS.WTSConnected;

                                    results.Add(new RemoteSession
                                    {
                                        SessionId = sessionId,
                                        ServerHost = targetHost,
                                        UserName = userName,
                                        WinStationName = winStation,
                                        ConnectState = state
                                    });
                                }
                            }
                        }
                    }

                    if (results.Count > 0)
                    {
                        Log($"Fallback recovered {results.Count} sessions via quser.");
                        return results;
                    }
                    else if (!string.IsNullOrWhiteSpace(error))
                    {
                        Log($"CLI fallback output: {error.Trim()}");
                    }
                }
            }
            catch (Exception ex)
            {
                Log($"CLI fallback failed: {ex.Message}");
            }

            return results;
        }

        public bool DisconnectSession(string serverHost, int sessionId)
        {
            bool isLocal = IsLocalServer(serverHost);
            string hostTarget = isLocal ? Environment.MachineName : serverHost.Trim();

            Log($"Disconnecting session {sessionId} on {hostTarget}...");

            IntPtr hServer = IntPtr.Zero;
            bool openedServer = false;
            try
            {
                hServer = isLocal ? WtsApi32.WTS_CURRENT_SERVER_HANDLE : WtsApi32.WTSOpenServer(hostTarget);
                openedServer = !isLocal;

                if (WtsApi32.WTSDisconnectSession(hServer, sessionId, false))
                {
                    Log($"Session {sessionId} disconnected successfully via WTS API.");
                    return true;
                }
            }
            catch (Exception ex)
            {
                Log($"WTS API Disconnect error: {ex.Message}");
            }
            finally
            {
                if (openedServer && hServer != IntPtr.Zero)
                    WtsApi32.WTSCloseServer(hServer);
            }

            // CLI fallback
            try
            {
                string safeHost = SanitizeHost(hostTarget);
                string tsdisconPath = GetSystemExecutablePath("tsdiscon.exe");
                Process.Start(new ProcessStartInfo
                {
                    FileName = tsdisconPath,
                    Arguments = $"{sessionId} /server:{safeHost}",
                    CreateNoWindow = true,
                    UseShellExecute = false
                })?.WaitForExit(5000);
                Log($"Triggered tsdiscon for session {sessionId}.");
                return true;
            }
            catch (Exception ex)
            {
                Log($"Failed to disconnect session: {ex.Message}");
                return false;
            }
        }

        public bool LogoffSession(string serverHost, int sessionId)
        {
            bool isLocal = IsLocalServer(serverHost);
            string hostTarget = isLocal ? Environment.MachineName : serverHost.Trim();

            Log($"Terminating / Logging off session {sessionId} on {hostTarget}...");

            IntPtr hServer = IntPtr.Zero;
            bool openedServer = false;
            try
            {
                hServer = isLocal ? WtsApi32.WTS_CURRENT_SERVER_HANDLE : WtsApi32.WTSOpenServer(hostTarget);
                openedServer = !isLocal;

                if (WtsApi32.WTSLogoffSession(hServer, sessionId, false))
                {
                    Log($"Session {sessionId} logged off successfully via WTS API.");
                    return true;
                }
            }
            catch (Exception ex)
            {
                Log($"WTS API Logoff error: {ex.Message}");
            }
            finally
            {
                if (openedServer && hServer != IntPtr.Zero)
                    WtsApi32.WTSCloseServer(hServer);
            }

            // CLI fallback
            try
            {
                string safeHost = SanitizeHost(hostTarget);
                string logoffPath = GetSystemExecutablePath("logoff.exe");
                Process.Start(new ProcessStartInfo
                {
                    FileName = logoffPath,
                    Arguments = $"{sessionId} /server:{safeHost}",
                    CreateNoWindow = true,
                    UseShellExecute = false
                })?.WaitForExit(5000);
                Log($"Triggered logoff CLI for session {sessionId}.");
                return true;
            }
            catch (Exception ex)
            {
                Log($"Failed to logoff session: {ex.Message}");
                return false;
            }
        }

        public bool SendMessage(string serverHost, int sessionId, string title, string message, int timeoutSeconds = 60)
        {
            bool isLocal = IsLocalServer(serverHost);
            string hostTarget = isLocal ? Environment.MachineName : serverHost.Trim();

            Log($"Sending message to session {sessionId} on {hostTarget}...");

            IntPtr hServer = IntPtr.Zero;
            bool openedServer = false;
            try
            {
                hServer = isLocal ? WtsApi32.WTS_CURRENT_SERVER_HANDLE : WtsApi32.WTSOpenServer(hostTarget);
                openedServer = !isLocal;

                // MB_OK | MB_ICONINFORMATION = 0x00000000 | 0x00000040 = 0x40
                int style = 0x00000040;
                int response = 0;

                if (WtsApi32.WTSSendMessage(hServer, sessionId, title, (title?.Length ?? 0) * 2, message, (message?.Length ?? 0) * 2, style, timeoutSeconds, out response, false))
                {
                    Log($"Message sent successfully to session {sessionId} via WTS API.");
                    return true;
                }
            }
            catch (Exception ex)
            {
                Log($"WTS API SendMessage error: {ex.Message}");
            }
            finally
            {
                if (openedServer && hServer != IntPtr.Zero)
                    WtsApi32.WTSCloseServer(hServer);
            }

            // Fallback via msg.exe
            try
            {
                string safeHost = SanitizeHost(hostTarget);
                string msgPath = GetSystemExecutablePath("msg.exe");
                // Replace double quotes and trim trailing backslashes to prevent CLI quotation escape issues
                string safeMsg = (message ?? string.Empty).Replace("\"", "'").TrimEnd('\\');
                Process.Start(new ProcessStartInfo
                {
                    FileName = msgPath,
                    Arguments = $"{sessionId} /server:{safeHost} /time:{timeoutSeconds} \"{safeMsg}\"",
                    CreateNoWindow = true,
                    UseShellExecute = false
                })?.WaitForExit(5000);
                Log($"Dispatched message via msg.exe to session {sessionId}.");
                return true;
            }
            catch (Exception ex)
            {
                Log($"Failed to send message: {ex.Message}");
                return false;
            }
        }
    }
}
