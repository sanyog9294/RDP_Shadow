using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RDPShadow.Services
{
    public static class CredentialEncryptor
    {
        // Application-specific cryptographic entropy to prevent unauthorized apps under same user context from decrypting passwords
        private static readonly byte[] AppEntropy = Encoding.UTF8.GetBytes("RDPShadow_DPAPI_Entropy_Salt_2026_@v1");

        public static string Encrypt(string plainText)
        {
            if (string.IsNullOrEmpty(plainText))
                return string.Empty;

            try
            {
                byte[] data = Encoding.UTF8.GetBytes(plainText);
                byte[] encrypted = ProtectedData.Protect(data, AppEntropy, DataProtectionScope.CurrentUser);
                return Convert.ToBase64String(encrypted);
            }
            catch
            {
                return string.Empty;
            }
        }

        public static string Decrypt(string cipherText)
        {
            if (string.IsNullOrEmpty(cipherText))
                return string.Empty;

            try
            {
                byte[] data = Convert.FromBase64String(cipherText);
                try
                {
                    // 1. Try with application entropy
                    byte[] decrypted = ProtectedData.Unprotect(data, AppEntropy, DataProtectionScope.CurrentUser);
                    return Encoding.UTF8.GetString(decrypted);
                }
                catch (CryptographicException)
                {
                    // 2. Backward compatibility fallback for connections saved before entropy was added
                    byte[] legacyDecrypted = ProtectedData.Unprotect(data, null, DataProtectionScope.CurrentUser);
                    return Encoding.UTF8.GetString(legacyDecrypted);
                }
            }
            catch
            {
                return string.Empty;
            }
        }

        /// <summary>
        /// Copies password to clipboard with automatic 20-second wipe and user security notification.
        /// </summary>
        public static void CopyPasswordToClipboardWithAutoClear(IWin32Window owner, string connectionName, string password, int timeoutSeconds = 20)
        {
            string targetName = string.IsNullOrWhiteSpace(connectionName) ? string.Empty : $" for '{connectionName}'";

            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show(
                    owner,
                    $"No password is saved{targetName}.",
                    "Copy Password",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            try
            {
                // Security Hardening (SEC-04): Package password with Windows 10/11 Clipboard History & Cloud Sync exclusion flags.
                // This ensures the password cannot be captured by the Win + V history drawer or synced across Microsoft accounts,
                // while still allowing the user to paste it normally into their remote session.
                var dataObject = new DataObject();
                dataObject.SetData(DataFormats.UnicodeText, password);
                dataObject.SetData(DataFormats.Text, password);

                // Exclude from Windows 10/11 Clipboard History (Win + V)
                dataObject.SetData("CanIncludeInClipboardHistory", new MemoryStream(new byte[4]));

                // Exclude from Microsoft Cloud Clipboard Sync across devices
                dataObject.SetData("CanUploadToCloudClipboard", new MemoryStream(new byte[4]));

                // Exclude from third-party clipboard monitors and snooping processes
                dataObject.SetData("ExcludeClipboardContentFromMonitorProcessing", new MemoryStream(new byte[4]));

                Clipboard.SetDataObject(dataObject, false);

                // Security Best Practice: Auto-clear password from clipboard after specified timeout (20s)
                string copiedPwd = password;
                Task.Delay(timeoutSeconds * 1000).ContinueWith(_ =>
                {
                    try
                    {
                        if (owner is Control c && !c.IsDisposed && c.IsHandleCreated)
                        {
                            c.BeginInvoke(new Action(() =>
                            {
                                try
                                {
                                    if (Clipboard.ContainsText() && Clipboard.GetText() == copiedPwd)
                                    {
                                        Clipboard.Clear();
                                    }
                                }
                                catch { }
                            }));
                        }
                        else
                        {
                            // If owner form was closed, clear via an STA thread
                            var thread = new System.Threading.Thread(() =>
                            {
                                try
                                {
                                    if (Clipboard.ContainsText() && Clipboard.GetText() == copiedPwd)
                                    {
                                        Clipboard.Clear();
                                    }
                                }
                                catch { }
                            });
                            thread.SetApartmentState(System.Threading.ApartmentState.STA);
                            thread.Start();
                        }
                    }
                    catch { }
                });

                MessageBox.Show(
                    owner,
                    $"Password{targetName} copied to clipboard!\n\nSecurity Protections Active:\n• Automatically cleared from clipboard in {timeoutSeconds} seconds.\n• Excluded from Windows Clipboard History (Win + V).\n• Excluded from Cloud Clipboard Synchronization.",
                    $"Copy Password (Auto-Clear in {timeoutSeconds}s)",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    owner,
                    $"Failed to copy to clipboard: {ex.Message}",
                    "Copy Password",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }
    }
}
