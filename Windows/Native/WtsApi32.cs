using System;
using System.Collections.Generic;
using System.Net;
using System.Runtime.InteropServices;
using RDPShadow.Models;

namespace RDPShadow.Native
{
    public static class WtsApi32
    {
        public static readonly IntPtr WTS_CURRENT_SERVER_HANDLE = IntPtr.Zero;

        [StructLayout(LayoutKind.Sequential)]
        public struct WTS_SESSION_INFO
        {
            public int SessionId;
            public IntPtr pWinStationName;
            public WTS_CONNECTSTATE_CLASS State;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct WTS_CLIENT_ADDRESS
        {
            public int AddressFamily; // 2 = AF_INET (IPv4), 23 = AF_INET6 (IPv6)
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 20)]
            public byte[] Address;
        }

        [DllImport("wtsapi32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        public static extern IntPtr WTSOpenServer(string pServerName);

        [DllImport("wtsapi32.dll")]
        public static extern void WTSCloseServer(IntPtr hServer);

        [DllImport("wtsapi32.dll", SetLastError = true, CharSet = CharSet.Unicode, EntryPoint = "WTSEnumerateSessionsW")]
        public static extern bool WTSEnumerateSessions(
            IntPtr hServer,
            int Reserved,
            int Version,
            ref IntPtr ppSessionInfo,
            ref int pCount);

        [DllImport("wtsapi32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        public static extern bool WTSQuerySessionInformation(
            IntPtr hServer,
            int SessionId,
            WTS_INFO_CLASS WTSInfoClass,
            out IntPtr ppBuffer,
            out int pBytesReturned);

        [DllImport("wtsapi32.dll")]
        public static extern void WTSFreeMemory(IntPtr pMemory);

        [DllImport("wtsapi32.dll", SetLastError = true)]
        public static extern bool WTSDisconnectSession(
            IntPtr hServer,
            int SessionId,
            bool bWait);

        [DllImport("wtsapi32.dll", SetLastError = true)]
        public static extern bool WTSLogoffSession(
            IntPtr hServer,
            int SessionId,
            bool bWait);

        [DllImport("wtsapi32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        public static extern bool WTSSendMessage(
            IntPtr hServer,
            int SessionId,
            string pTitle,
            int TitleLength,
            string pMessage,
            int MessageLength,
            int Style,
            int Timeout,
            out int pResponse,
            bool bWait);

        public static string QuerySessionString(IntPtr hServer, int sessionId, WTS_INFO_CLASS infoClass)
        {
            IntPtr buffer = IntPtr.Zero;
            try
            {
                if (WTSQuerySessionInformation(hServer, sessionId, infoClass, out buffer, out int bytesReturned) && buffer != IntPtr.Zero)
                {
                    return Marshal.PtrToStringUni(buffer) ?? string.Empty;
                }
            }
            catch
            {
                // Ignore query exceptions for disconnected/system sessions
            }
            finally
            {
                if (buffer != IntPtr.Zero)
                {
                    WTSFreeMemory(buffer);
                }
            }
            return string.Empty;
        }

        public static string QueryClientIp(IntPtr hServer, int sessionId)
        {
            IntPtr buffer = IntPtr.Zero;
            try
            {
                if (WTSQuerySessionInformation(hServer, sessionId, WTS_INFO_CLASS.WTSClientAddress, out buffer, out int bytesReturned) && buffer != IntPtr.Zero)
                {
                    var clientAddress = (WTS_CLIENT_ADDRESS)Marshal.PtrToStructure(buffer, typeof(WTS_CLIENT_ADDRESS));
                    // 2 = AF_INET (IPv4)
                    if (clientAddress.AddressFamily == 2 && clientAddress.Address != null && clientAddress.Address.Length >= 6)
                    {
                        // In WTS_CLIENT_ADDRESS, IP starts at index 2 for IPv4
                        return $"{clientAddress.Address[2]}.{clientAddress.Address[3]}.{clientAddress.Address[4]}.{clientAddress.Address[5]}";
                    }
                }
            }
            catch
            {
                // Ignore
            }
            finally
            {
                if (buffer != IntPtr.Zero)
                {
                    WTSFreeMemory(buffer);
                }
            }
            return string.Empty;
        }
    }
}
