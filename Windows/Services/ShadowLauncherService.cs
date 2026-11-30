using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using RDPShadow.Models;

namespace RDPShadow.Services
{
    public class ShadowLauncherService
    {
        public event Action<string> OnLog;

        private void Log(string message)
        {
            OnLog?.Invoke($"[{DateTime.Now:HH:mm:ss}] {message}");
        }

        private static readonly Regex HostRegex = new Regex(@"^[a-zA-Z0-9_\-\.:\[\]]+$", RegexOptions.Compiled);

        private bool ValidateHost(string host, out string cleanHost, out string error)
        {
            cleanHost = (host ?? string.Empty).Trim();
            error = string.Empty;

            if (string.IsNullOrWhiteSpace(cleanHost))
            {
                cleanHost = "localhost";
                return true;
            }

            // Reject characters that can inject switches or commands
            if (!HostRegex.IsMatch(cleanHost) || cleanHost.Contains(" ") || cleanHost.Contains("\"") || cleanHost.Contains("'"))
            {
                error = "Security Warning: Server host contains invalid characters or command injection vectors.";
                return false;
            }

            return true;
        }

        private string GetMstscPath()
        {
            string system32 = Environment.GetFolderPath(Environment.SpecialFolder.System);
            string fullPath = Path.Combine(system32, "mstsc.exe");
            return File.Exists(fullPath) ? fullPath : "mstsc.exe";
        }

        public bool LaunchShadow(
            string serverHost,
            int sessionId,
            ShadowControlMode controlMode,
            bool bypassConsentPrompt,
            out string commandExecuted,
            out string errorMessage)
        {
            commandExecuted = string.Empty;
            errorMessage = string.Empty;

            if (!ValidateHost(serverHost, out string cleanHost, out errorMessage))
            {
                Log(errorMessage);
                return false;
            }

            try
            {
                StringBuilder args = new StringBuilder();

                // 1. Target Server
                bool isLocal = string.IsNullOrWhiteSpace(cleanHost) ||
                               cleanHost.Equals("localhost", StringComparison.OrdinalIgnoreCase) ||
                               cleanHost.Equals("127.0.0.1", StringComparison.OrdinalIgnoreCase) ||
                               cleanHost.Equals(".", StringComparison.OrdinalIgnoreCase) ||
                               cleanHost.Equals(Environment.MachineName, StringComparison.OrdinalIgnoreCase);

                if (!isLocal)
                {
                    args.Append($"/v:{cleanHost} ");
                }

                // 2. Shadow Session ID (validate non-negative)
                if (sessionId < 0)
                {
                    errorMessage = "Invalid Session ID.";
                    return false;
                }
                args.Append($"/shadow:{sessionId} ");

                // 3. Control Mode
                if (controlMode == ShadowControlMode.FullControl)
                {
                    args.Append("/control ");
                }

                // 4. Consent Prompt
                if (bypassConsentPrompt)
                {
                    args.Append("/noConsentPrompt ");
                }

                string finalArgs = args.ToString().Trim();
                string mstscPath = GetMstscPath();
                commandExecuted = $"\"{mstscPath}\" {finalArgs}";

                Log($"Launching RDP Shadow session securely: {commandExecuted}");

                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = mstscPath,
                    Arguments = finalArgs,
                    UseShellExecute = false
                };

                Process process = Process.Start(psi);
                if (process != null)
                {
                    Log($"mstsc.exe process started (PID: {process.Id}).");
                    return true;
                }
                else
                {
                    errorMessage = "Failed to launch mstsc.exe process.";
                    Log(errorMessage);
                    return false;
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                Log($"Error executing shadow command: {ex.Message}");
                return false;
            }
        }

        public bool LaunchRdp(string serverHost, out string commandExecuted, out string errorMessage)
        {
            commandExecuted = string.Empty;
            errorMessage = string.Empty;

            if (!ValidateHost(serverHost, out string cleanHost, out errorMessage))
            {
                Log(errorMessage);
                return false;
            }

            try
            {
                string args = $"/v:{cleanHost}";
                string mstscPath = GetMstscPath();
                commandExecuted = $"\"{mstscPath}\" {args}";

                Log($"Launching Standard RDP session securely: {commandExecuted}");

                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = mstscPath,
                    Arguments = args,
                    UseShellExecute = false
                };

                Process process = Process.Start(psi);
                if (process != null)
                {
                    Log($"mstsc.exe process started (PID: {process.Id}).");
                    return true;
                }
                else
                {
                    errorMessage = "Failed to launch mstsc.exe process.";
                    Log(errorMessage);
                    return false;
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                Log($"Error launching RDP: {ex.Message}");
                return false;
            }
        }
    }
}
