using System;
using RDPShadow.Services;
using System.Web.Script.Serialization;

namespace RDPShadow.Models
{
    public enum ConnectionQuality
    {
        Low,       // 16-bit color, wallpaper/animations disabled (fastest, zero lag)
        Medium,    // 24-bit color, basic features
        High       // 32-bit color, full visual fidelity
    }

    public enum ConnectionMode
    {
        StandardRdp,
        ShadowView,
        ShadowControl
    }

    public class SavedConnection
    {
        public string Id { get; set; }

        // Encrypted storage attributes stored into JSON
        public string EncryptedName { get; set; }
        public string EncryptedHost { get; set; }
        public string EncryptedUsername { get; set; }
        public string EncryptedPassword { get; set; }
        public string EncryptedNotes { get; set; }

        public ConnectionMode Mode { get; set; }
        public ConnectionQuality Quality { get; set; }
        public bool SmartSizing { get; set; }
        public bool AlwaysTrustCertificate { get; set; }
        public bool RedirectClipboard { get; set; }
        public bool RedirectDrives { get; set; }
        public bool RedirectPrinters { get; set; }
        public bool RedirectPorts { get; set; }
        public bool RedirectSmartCards { get; set; }
        public DateTime? LastConnected { get; set; }

        private string _legacyName;
        private string _legacyHost;
        private string _legacyUsername;
        private string _legacyNotes;

        public SavedConnection()
        {
            Id = Guid.NewGuid().ToString("N");
            Mode = ConnectionMode.StandardRdp;
            Quality = ConnectionQuality.Low;
            SmartSizing = true;
            AlwaysTrustCertificate = false;
            RedirectClipboard = true;  // Enabled by default (Copy-Paste Text/Clipboard)
            RedirectDrives = false;    // Disabled by default (Do NOT mount/list local drives on remote PC)
            RedirectPrinters = false;  // Disabled by default
            RedirectPorts = false;     // Disabled by default
            RedirectSmartCards = false;// Disabled by default
        }

        // Plain text properties mapped to encrypted storage (marked [ScriptIgnore] so serializer never emits plain text)
        [ScriptIgnore]
        public string Name
        {
            get => !string.IsNullOrEmpty(EncryptedName) ? CredentialEncryptor.Decrypt(EncryptedName) : (_legacyName ?? string.Empty);
            set
            {
                _legacyName = value;
                EncryptedName = CredentialEncryptor.Encrypt(value);
            }
        }

        [ScriptIgnore]
        public string Host
        {
            get => !string.IsNullOrEmpty(EncryptedHost) ? CredentialEncryptor.Decrypt(EncryptedHost) : (_legacyHost ?? string.Empty);
            set
            {
                _legacyHost = value;
                EncryptedHost = CredentialEncryptor.Encrypt(value);
            }
        }

        [ScriptIgnore]
        public string Username
        {
            get => !string.IsNullOrEmpty(EncryptedUsername) ? CredentialEncryptor.Decrypt(EncryptedUsername) : (_legacyUsername ?? string.Empty);
            set
            {
                _legacyUsername = value;
                EncryptedUsername = CredentialEncryptor.Encrypt(value);
            }
        }

        [ScriptIgnore]
        public string Password
        {
            get => CredentialEncryptor.Decrypt(EncryptedPassword);
            set => EncryptedPassword = CredentialEncryptor.Encrypt(value);
        }

        [ScriptIgnore]
        public string Notes
        {
            get => !string.IsNullOrEmpty(EncryptedNotes) ? CredentialEncryptor.Decrypt(EncryptedNotes) : (_legacyNotes ?? string.Empty);
            set
            {
                _legacyNotes = value;
                EncryptedNotes = CredentialEncryptor.Encrypt(value);
            }
        }

        // Backward compatibility deserialization receivers for legacy plain text records
        public string NameLegacy
        {
            get => null;
            set { if (!string.IsNullOrEmpty(value) && string.IsNullOrEmpty(EncryptedName)) Name = value; }
        }

        public string HostLegacy
        {
            get => null;
            set { if (!string.IsNullOrEmpty(value) && string.IsNullOrEmpty(EncryptedHost)) Host = value; }
        }

        public string UsernameLegacy
        {
            get => null;
            set { if (!string.IsNullOrEmpty(value) && string.IsNullOrEmpty(EncryptedUsername)) Username = value; }
        }

        public string NotesLegacy
        {
            get => null;
            set { if (!string.IsNullOrEmpty(value) && string.IsNullOrEmpty(EncryptedNotes)) Notes = value; }
        }

        [ScriptIgnore]
        public string DisplayMode
        {
            get
            {
                switch (Mode)
                {
                    case ConnectionMode.StandardRdp:
                        return "Standard RDP (Tab)";
                    case ConnectionMode.ShadowView:
                        return "Shadow (View Only)";
                    case ConnectionMode.ShadowControl:
                        return "Shadow (Control)";
                    default:
                        return "Standard RDP";
                }
            }
        }

        [ScriptIgnore]
        public string DisplayQuality
        {
            get
            {
                switch (Quality)
                {
                    case ConnectionQuality.Low:
                        return "Low (Fast / Smooth)";
                    case ConnectionQuality.Medium:
                        return "Medium";
                    case ConnectionQuality.High:
                        return "High";
                    default:
                        return "Low";
                }
            }
        }

        [ScriptIgnore]
        public string DisplayLastConnected => LastConnected.HasValue ? LastConnected.Value.ToString("yyyy-MM-dd HH:mm") : "Never";
    }
}
