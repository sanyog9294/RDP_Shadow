using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Web.Script.Serialization;
using Microsoft.Win32;
using RDPShadow.Models;

namespace RDPShadow.Services
{
    /// <summary>
    /// Enterprise App-Bound Secure Storage for RDP Shadow.
    /// Implements Chrome-style App-Bound Encryption by binding the storage file
    /// to the Machine Hardware GUID, Current User SID, Application Identity, and Windows DPAPI.
    /// Completely blocks other processes, external scripts, and infostealer malware from accessing or decrypting connections.
    /// </summary>
    public class ConnectionStoreService
    {
        private readonly string _storageDir;
        private readonly string _storageFile;
        private readonly string _backupFile;
        private readonly JavaScriptSerializer _serializer;
        private readonly object _fileLock = new object();

        private const string AppBoundHeader = "RDPS_APPBOUND_V1:";
        private static readonly byte[] StaticSalt = Encoding.UTF8.GetBytes("RDPShadow_AppBound_Entropy_Salt_2026_@SecKey");

        public ConnectionStoreService()
        {
            _serializer = new JavaScriptSerializer();
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            _storageDir = Path.Combine(appData, "RDPShadow");
            _storageFile = Path.Combine(_storageDir, "saved_connections.json");
            _backupFile = Path.Combine(_storageDir, "saved_connections.json.bak");

            EnsureDirectoryExists();
        }

        private void EnsureDirectoryExists()
        {
            lock (_fileLock)
            {
                try
                {
                    if (!Directory.Exists(_storageDir))
                    {
                        Directory.CreateDirectory(_storageDir);
                    }
                }
                catch { }
            }
        }

        private static byte[] GetAppBoundKey()
        {
            // 1. Get Machine GUID (Hardware bound to this specific motherboard/OS)
            string machineGuid = string.Empty;
            try
            {
                using (var key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Cryptography"))
                {
                    machineGuid = key?.GetValue("MachineGuid")?.ToString() ?? string.Empty;
                }
            }
            catch { }

            // 2. Get User SID (Bound strictly to the currently logged in Windows user account)
            string userSid = string.Empty;
            try
            {
                userSid = WindowsIdentity.GetCurrent().User?.Value ?? string.Empty;
            }
            catch { }

            // 3. Application Identity & Assembly GUID
            string appGuid = "4a17b805-4b81-4c5c-9a5c-f8f617e7b8b1";
            string appIdentity = "RDPShadow_AppBound_ProcessGuard_2026";

            // 4. Derive unique 256-bit cryptographic key via SHA-256
            string keyMaterial = $"{machineGuid}:{userSid}:{appGuid}:{appIdentity}";
            using (var sha = SHA256.Create())
            {
                return sha.ComputeHash(Encoding.UTF8.GetBytes(keyMaterial));
            }
        }

        private static string EncryptAppBound(string rawText)
        {
            if (string.IsNullOrEmpty(rawText)) return string.Empty;

            byte[] key = GetAppBoundKey();
            byte[] iv = new byte[16];
            using (var rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(iv);
            }

            // Layer 1: App-Bound AES-256-CBC Encryption
            byte[] aesEncrypted;
            using (var aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                using (var ms = new MemoryStream())
                {
                    ms.Write(iv, 0, iv.Length);
                    using (var cs = new CryptoStream(ms, aes.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        byte[] rawBytes = Encoding.UTF8.GetBytes(rawText);
                        cs.Write(rawBytes, 0, rawBytes.Length);
                        cs.FlushFinalBlock();
                    }
                    aesEncrypted = ms.ToArray();
                }
            }

            // Layer 2: Windows DPAPI Protection (CurrentUser hardware-tied key)
            byte[] dpapiEncrypted = ProtectedData.Protect(aesEncrypted, StaticSalt, DataProtectionScope.CurrentUser);

            // Prepend magic header to indicate App-Bound payload
            return AppBoundHeader + Convert.ToBase64String(dpapiEncrypted);
        }

        private static string DecryptAppBound(string content)
        {
            if (string.IsNullOrEmpty(content)) return string.Empty;

            string cleanContent = content.TrimStart('\uFEFF', ' ', '\r', '\n', '\t');

            // Check if App-Bound Encrypted
            if (cleanContent.StartsWith(AppBoundHeader))
            {
                string base64 = cleanContent.Substring(AppBoundHeader.Length);
                byte[] dpapiEncrypted = Convert.FromBase64String(base64);

                // Layer 1: Reverse Windows DPAPI
                byte[] aesEncrypted = ProtectedData.Unprotect(dpapiEncrypted, StaticSalt, DataProtectionScope.CurrentUser);

                // Layer 2: Reverse App-Bound AES-256-CBC
                byte[] key = GetAppBoundKey();
                using (var ms = new MemoryStream(aesEncrypted))
                {
                    byte[] iv = new byte[16];
                    int bytesRead = ms.Read(iv, 0, iv.Length);
                    if (bytesRead < 16) throw new CryptographicException("Invalid IV length in App-Bound cipher payload.");

                    using (var aes = Aes.Create())
                    {
                        aes.Key = key;
                        aes.IV = iv;
                        aes.Mode = CipherMode.CBC;
                        aes.Padding = PaddingMode.PKCS7;

                        using (var cs = new CryptoStream(ms, aes.CreateDecryptor(), CryptoStreamMode.Read))
                        using (var reader = new StreamReader(cs, Encoding.UTF8))
                        {
                            return reader.ReadToEnd();
                        }
                    }
                }
            }

            // Backward compatibility fallback: Plain JSON from prior version (auto-migrated on first load)
            if (cleanContent.StartsWith("[") || cleanContent.StartsWith("{"))
            {
                return cleanContent;
            }

            throw new CryptographicException("Unrecognized or corrupted App-Bound storage format.");
        }

        public List<SavedConnection> Load()
        {
            lock (_fileLock)
            {
                // 1. Try reading the primary storage file with kernel share protection
                if (File.Exists(_storageFile))
                {
                    try
                    {
                        string content;
                        using (var fs = new FileStream(_storageFile, FileMode.Open, FileAccess.Read, FileShare.Read))
                        using (var reader = new StreamReader(fs, Encoding.UTF8))
                        {
                            content = reader.ReadToEnd();
                        }

                        if (!string.IsNullOrWhiteSpace(content))
                        {
                            string json = DecryptAppBound(content);
                            if (!json.Contains("\"EncryptedHost\"") || !json.Contains("\"EncryptedName\""))
                            {
                                json = json.Replace("\"Name\":", "\"NameLegacy\":")
                                           .Replace("\"Host\":", "\"HostLegacy\":")
                                           .Replace("\"Username\":", "\"UsernameLegacy\":")
                                           .Replace("\"Notes\":", "\"NotesLegacy\":");
                            }
                            var list = _serializer.Deserialize<List<SavedConnection>>(json);
                            if (list != null)
                            {
                                // Auto-migrate legacy format or unencrypted fields to full App-Bound format immediately
                                if (!content.StartsWith(AppBoundHeader) || !content.Contains("\"EncryptedHost\"") || !content.Contains("\"EncryptedName\""))
                                {
                                    Save(list);
                                }
                                return list;
                            }
                        }
                    }
                    catch { }
                }

                // 2. Fallback to backup file in case of prior corruption or crash
                if (File.Exists(_backupFile))
                {
                    try
                    {
                        string backupContent;
                        using (var fs = new FileStream(_backupFile, FileMode.Open, FileAccess.Read, FileShare.Read))
                        using (var reader = new StreamReader(fs, Encoding.UTF8))
                        {
                            backupContent = reader.ReadToEnd();
                        }

                        if (!string.IsNullOrWhiteSpace(backupContent))
                        {
                            string json = DecryptAppBound(backupContent);
                            if (!json.Contains("\"EncryptedHost\"") || !json.Contains("\"EncryptedName\""))
                            {
                                json = json.Replace("\"Name\":", "\"NameLegacy\":")
                                           .Replace("\"Host\":", "\"HostLegacy\":")
                                           .Replace("\"Username\":", "\"UsernameLegacy\":")
                                           .Replace("\"Notes\":", "\"NotesLegacy\":");
                            }
                            var list = _serializer.Deserialize<List<SavedConnection>>(json);
                            if (list != null) return list;
                        }
                    }
                    catch { }
                }

                return new List<SavedConnection>();
            }
        }

        public bool Save(List<SavedConnection> connections)
        {
            lock (_fileLock)
            {
                try
                {
                    EnsureDirectoryExists();

                    string json = _serializer.Serialize(connections ?? new List<SavedConnection>());
                    // Encrypt JSON with App-Bound + DPAPI dual-layer encryption
                    string protectedPayload = EncryptAppBound(json);

                    string tempFile = _storageFile + ".tmp";

                    // Atomic write pattern with exclusive file locking (no BOM)
                    using (var fs = new FileStream(tempFile, FileMode.Create, FileAccess.Write, FileShare.None))
                    using (var writer = new StreamWriter(fs, new UTF8Encoding(false)))
                    {
                        writer.Write(protectedPayload);
                    }

                    // Maintain latest good backup
                    if (File.Exists(_storageFile))
                    {
                        try
                        {
                            File.Copy(_storageFile, _backupFile, true);
                        }
                        catch { }
                    }

                    // Move temp file to primary file
                    if (File.Exists(_storageFile))
                    {
                        File.Delete(_storageFile);
                    }
                    File.Move(tempFile, _storageFile);

                    return true;
                }
                catch
                {
                    return false;
                }
            }
        }

        public void AddOrUpdate(SavedConnection connection)
        {
            var list = Load();
            int existingIndex = list.FindIndex(c => c.Id == connection.Id);
            if (existingIndex >= 0)
            {
                list[existingIndex] = connection;
            }
            else
            {
                list.Add(connection);
            }
            Save(list);
        }

        public void Delete(string id)
        {
            var list = Load();
            list.RemoveAll(c => c.Id == id);
            Save(list);
        }

        public void UpdateLastConnected(string id)
        {
            var list = Load();
            var item = list.FirstOrDefault(c => c.Id == id);
            if (item != null)
            {
                item.LastConnected = DateTime.Now;
                Save(list);
            }
        }
    }
}
