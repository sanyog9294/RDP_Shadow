using System;

namespace RDPShadow.Models
{
    public class RemoteSession
    {
        public int SessionId { get; set; }
        public string ServerHost { get; set; } = "localhost";
        public string WinStationName { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string DomainName { get; set; } = string.Empty;
        public string ClientName { get; set; } = string.Empty;
        public string ClientIp { get; set; } = string.Empty;
        public WTS_CONNECTSTATE_CLASS ConnectState { get; set; }
        public DateTime? LogonTime { get; set; }
        public DateTime? DisconnectTime { get; set; }
        public DateTime? LastInputTime { get; set; }
        public string IdleTimeDisplay { get; set; } = "-";

        public string FullUserName
        {
            get
            {
                if (string.IsNullOrWhiteSpace(UserName))
                    return "-";
                if (!string.IsNullOrWhiteSpace(DomainName))
                    return $"{DomainName}\\{UserName}";
                return UserName;
            }
        }

        public string StateDisplay
        {
            get
            {
                switch (ConnectState)
                {
                    case WTS_CONNECTSTATE_CLASS.WTSActive:
                        return "Active";
                    case WTS_CONNECTSTATE_CLASS.WTSConnected:
                        return "Connected";
                    case WTS_CONNECTSTATE_CLASS.WTSConnectQuery:
                        return "Connecting";
                    case WTS_CONNECTSTATE_CLASS.WTSShadow:
                        return "Shadowing";
                    case WTS_CONNECTSTATE_CLASS.WTSDisconnected:
                        return "Disconnected";
                    case WTS_CONNECTSTATE_CLASS.WTSIdle:
                        return "Idle";
                    case WTS_CONNECTSTATE_CLASS.WTSListen:
                        return "Listening";
                    case WTS_CONNECTSTATE_CLASS.WTSReset:
                        return "Reset";
                    case WTS_CONNECTSTATE_CLASS.WTSDown:
                        return "Down";
                    case WTS_CONNECTSTATE_CLASS.WTSInit:
                        return "Initializing";
                    default:
                        return ConnectState.ToString();
                }
            }
        }

        public bool IsUserSession => !string.IsNullOrWhiteSpace(UserName) && ConnectState != WTS_CONNECTSTATE_CLASS.WTSListen;

        public bool CanShadow => ConnectState == WTS_CONNECTSTATE_CLASS.WTSActive || ConnectState == WTS_CONNECTSTATE_CLASS.WTSConnected;

        public override string ToString()
        {
            return $"ID: {SessionId} | User: {FullUserName} | State: {StateDisplay} | Client: {ClientName}";
        }
    }
}
