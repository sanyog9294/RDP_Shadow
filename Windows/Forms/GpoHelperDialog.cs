using System;
using System.Security.Principal;
using System.Windows.Forms;
using Microsoft.Win32;

namespace RDPShadow.Forms
{
    public partial class GpoHelperDialog : Form
    {
        private const string RDP_POLICY_KEY = @"SOFTWARE\Policies\Microsoft\Windows NT\Terminal Services";
        private const string SHADOW_VAL_NAME = "Shadow";

        public GpoHelperDialog()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true
            );
            this.DoubleBuffered = true;

            InitializeComponent();
            try { this.Icon = System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }
            CheckCurrentLocalPolicy();
        }

        private bool IsAdmin()
        {
            try
            {
                using (var identity = WindowsIdentity.GetCurrent())
                {
                    var principal = new WindowsPrincipal(identity);
                    return principal.IsInRole(WindowsBuiltInRole.Administrator);
                }
            }
            catch
            {
                return false;
            }
        }

        private void CheckCurrentLocalPolicy()
        {
            try
            {
                using (var key = Registry.LocalMachine.OpenSubKey(RDP_POLICY_KEY))
                {
                    if (key != null)
                    {
                        object val = key.GetValue(SHADOW_VAL_NAME);
                        if (val != null)
                        {
                            int intVal = Convert.ToInt32(val);
                            lblLocalStatus.Text = $"Current Local Shadow Policy: Set to {intVal} ({GetPolicyDescription(intVal)})";
                            lblLocalStatus.ForeColor = System.Drawing.Color.Green;
                            return;
                        }
                    }
                }
                lblLocalStatus.Text = "Current Local Shadow Policy: Not configured (defaults to with user's permission or disabled).";
                lblLocalStatus.ForeColor = System.Drawing.Color.DarkOrange;
            }
            catch (Exception ex)
            {
                lblLocalStatus.Text = $"Error reading local registry: {ex.Message}";
                lblLocalStatus.ForeColor = System.Drawing.Color.Red;
            }
        }

        private string GetPolicyDescription(int val)
        {
            switch (val)
            {
                case 0: return "No remote control allowed";
                case 1: return "Full Control with user's permission";
                case 2: return "Full Control without user's permission (Direct)";
                case 3: return "View Session with user's permission";
                case 4: return "View Session without user's permission (Direct)";
                default: return $"Custom value: {val}";
            }
        }

        private void btnSetFullControlNoConsent_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show(
                "Setting Shadow Policy to 'Full Control without User Consent' (Shadow = 2) allows administrators to directly view and control active user sessions on this machine without a consent prompt.\n\n" +
                "Compliance & Legal Warning:\n" +
                "Ensure this configuration complies with applicable organizational IT policies, employment agreements, and privacy regulations (GDPR, IT Act, ECPA).\n\n" +
                "Do you wish to proceed?",
                "Security & Compliance Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                ApplyRegistryPolicy(2, "Full Control without user's permission (Direct Shadowing)");
            }
        }

        private void btnSetFullControlWithConsent_Click(object sender, EventArgs e)
        {
            ApplyRegistryPolicy(1, "Full Control with user's permission (Standard Shadowing)");
        }

        private void ApplyRegistryPolicy(int shadowValue, string description)
        {
            if (!IsAdmin())
            {
                MessageBox.Show(
                    "Administrator privileges are required to modify the local machine's Terminal Services policy in HKLM.\n\nPlease restart RDPShadow as Administrator to apply this setting.",
                    "Admin Elevation Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var key = Registry.LocalMachine.CreateSubKey(RDP_POLICY_KEY))
                {
                    if (key != null)
                    {
                        key.SetValue(SHADOW_VAL_NAME, shadowValue, RegistryValueKind.DWord);
                        MessageBox.Show($"Shadow Policy successfully updated to: {shadowValue}\n({description})", "Policy Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CheckCurrentLocalPolicy();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to write registry key: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCopyScript_Click(object sender, EventArgs e)
        {
            string script = @"# Run in elevated PowerShell on target remote machines to enable RDP Shadowing:
# 1. Enable Shadow Policy (Full Control without user prompt)
$path = 'HKLM:\SOFTWARE\Policies\Microsoft\Windows NT\Terminal Services'
if (-not (Test-Path $path)) { New-Item -Path $path -Force }
Set-ItemProperty -Path $path -Name 'Shadow' -Value 2 -Type DWord

# 2. Allow Remote RPC connections for WTS APIs
Set-ItemProperty -Path 'HKLM:\SYSTEM\CurrentControlSet\Control\Terminal Server' -Name 'AllowRemoteRPC' -Value 1 -Type DWord

# 3. Enable Remote Desktop and Shadowing Firewall Rules
Enable-NetFirewallRule -DisplayGroup 'Remote Desktop'
Enable-NetFirewallRule -Name 'RemoteDesktop-Shadow-In-TCP' -ErrorAction SilentlyContinue

Write-Host 'RDP Shadowing successfully configured!' -ForegroundColor Green";

            Clipboard.SetText(script);
            MessageBox.Show("PowerShell script copied to clipboard! You can paste and run this on any remote Windows client/server.", "Copied", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
