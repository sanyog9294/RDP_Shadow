# RDP Shadow - Technical Architecture & Engineering Specifications

This document outlines the technical architecture, component design, interop boundaries, and cryptographic models implemented in **RDP Shadow**.

---

## 1. System Overview

RDP Shadow is a dual-platform client designed for high-density Remote Desktop management and administrative shadowing.
- **Windows Architecture**: Native C# .NET Framework 4.8 application built on Windows Forms with Win32/COM interop (`mstscax.dll`, `wtsapi32.dll`, `user32.dll`).
- **Linux Architecture**: Python 3 application built on GTK+ 3 (via PyGObject) integrating the FreeRDP client suite (`xfreerdp`) with X11 window embedding.

```
+-------------------------------------------------------------------------------+
|                                USER INTERFACE                                 |
|   +-----------------------------------------------------------------------+   |
|   | ChromeTabStrip (Double-buffered, drag reordering, overflow scroll)    |   |
|   +-----------------------------------------------------------------------+   |
|   | Home Tab Panel                    | Active RdpSessionPanel (Embedded) |   |
|   | - SmoothDataGridView (Device List)| - ActiveX AxMsRdpClient7          |   |
|   | - Quick Connect Omnibox           | - Auto-Fit Smart Sizing           |   |
|   | - Footer Info Panels              | - Full Screen Floating Toolbar    |   |
|   +-----------------------------------------------------------------------+   |
+-------------------------------------------------------------------------------+
                                        |
+-------------------------------------------------------------------------------+
|                            BUSINESS LOGIC LAYER                               |
|   +-----------------------------------------------------------------------+   |
|   | ConnectionStoreService    | ShadowLauncherService | SessionManager    |   |
|   | - Atomic Temp File Swaps  | - Target Validation   | - WTS Enum/Query  |   |
|   | - Backup Recovery Sync    | - Mode & Flag Builder | - CLI Fallbacks   |   |
|   +-----------------------------------------------------------------------+   |
+-------------------------------------------------------------------------------+
                                        |
+-------------------------------------------------------------------------------+
|                         NATIVE INTEROP & SECURITY                             |
|   +-----------------------------------------------------------------------+   |
|   | Cryptography              | Native Win32 / COM    | Memory Hygiene    |   |
|   | - Field-Level DPAPI       | - wtsapi32.dll (WTS)  | - Password Wipe   |   |
|   | - App-Bound AES-256-CBC   | - user32.dll (Focus)  | - Process Exit    |   |
|   +-----------------------------------------------------------------------+   |
+-------------------------------------------------------------------------------+
```

---

## 2. Windows Client Implementation

### Component Breakdown

#### A. Controls (`Windows/Controls/`)
- `ChromeTabStrip.cs`: Custom owner-drawn tab control mimicking Google Chrome and Edge.
  - Implements `AllPaintingInWmPaint`, `OptimizedDoubleBuffer`, `UserPaint`, and `ResizeRedraw`.
  - Fixed-width tabs (`HomeTabWidth = 76`, `SessionTabWidth = 145`).
  - Drag-and-drop tab sequence reordering with mouse capture.
  - Viewport scroll engine with left and right navigation buttons when tab count exceeds available width.
  - Optical vector iconography (`ComputerIconHelper.DrawHomeIcon` and `DrawComputerIcon`) achieving 0.5px sub-pixel vertical alignment with text.
- `SmoothDataGridView.cs`: Subclassed `DataGridView` optimized for large device lists.
  - Intercepts `OnEnter`, `OnMouseDown`, and `OnMouseWheel`.
  - Automatically synchronizes `CurrentCell` to the clicked or visible row to prevent the native WinForms bug where scrolling down and clicking resets view back to Row 0.
  - Double-buffered reflection applied on initialization to eliminate repaint flicker.
- `HomeFooterPanel.cs`: Tabbed dashboard component featuring `About`, `Help`, and `Support` views.
- `RoundedButton.cs`: Anti-aliased flat button control supporting custom corner radiuses, hover states, and smooth color transitions.

#### B. Forms & Dialogs (`Windows/Forms/`)
- `MainForm.cs`: Master container window managing toolbar, navigation buttons, omnibox, content container, and tab switching. Enforces clean process termination on close via `Environment.Exit(0)`.
- `RdpSessionPanel.cs`: Encapsulates the embedded Microsoft RDP ActiveX COM control (`AxMsRdpClient7NotSafeForScripting`).
  - Implements Smart Sizing (`AdvancedSettings7.SmartSizing = true`).
  - Active memory zeroization: Wipes `ClearTextPassword` as soon as `OnConnected` fires.
  - Synthetic Keystroke Injection: Implements `PastePassword` using hardware scan codes with foreground window verification.
  - Full-screen container switching with collapsible floating control bar.
- `SelectConnectionDialog.cs`: Modal popup (`[+]` button) providing live filterable connection picker.
- `EditConnectionDialog.cs`: Connection editor supporting standard RDP, Shadow View, and Shadow Control modes, color quality selection, and credential encryption.
- `GpoHelperDialog.cs`: One-click utility inspecting and configuring shadow Group Policies in `HKLM\SOFTWARE\Policies\Microsoft\Windows NT\Terminal Services`.
- `SendMessageDialog.cs`: Broadcast alert utility sending pop-up dialogs to target terminal sessions.
- `FullScreenOptionsDialog.cs`: Interactive dialog offering Full Screen vs. Single Window viewing preferences.
- `DonateDialog.cs`: Support and donation interface.

#### C. Services (`Windows/Services/`)
- `ConnectionStoreService.cs`: Persistence engine for `%APPDATA%\RDPShadow\saved_connections.json`.
  - Derives App-Bound AES-256 key from `MachineGuid` + `UserSID` + `AssemblyGuid` + static entropy salt.
  - Wraps storage with DPAPI CurrentUser protection.
  - Performs atomic disk updates via temp file swaps with `FileShare.None` locking.
  - Maintains automatic `.bak` recovery copy.
  - Seamlessly auto-migrates legacy unencrypted connection files on startup.
- `CredentialEncryptor.cs`: Utility handling field-level DPAPI protection and clipboard security (Win+V exclusion flags and 20s auto-clear).
- `ShadowLauncherService.cs`: Formulates and executes `mstsc.exe` command strings with strict regex validation (`^[a-zA-Z0-9_\-\.:\[\]]+$`).
- `SessionManagerService.cs`: Queries remote and local sessions via native `WtsApi32` and handles graceful fallback to `quser.exe`, `tsdiscon.exe`, `logoff.exe`, and `msg.exe`.

#### D. Native Interop (`Windows/Native/`)
- `WtsApi32.cs`: P/Invoke wrappers for `WTSEnumerateSessions`, `WTSQuerySessionInformation`, `WTSOpenServer`, `WTSCloseServer`, `WTSDisconnectSession`, `WTSLogoffSession`, `WTSSendMessage`, `WTSFreeMemory`.
- `InputSimulator.cs`: Win32 `SendInput` hardware scan code synthesizer for GPO/Ctrl+Alt+Del logon screen password delivery.

---

## 3. Cryptographic Data Flow

```
[User Input: IP, Username, Password, Name, Notes]
                       |
                       v
         [Field-Level Encryption: DPAPI]
     ProtectedData.Protect(data, AppEntropy, CurrentUser)
                       |
                       v
            [Encrypted Model Entity]
  (EncryptedName, EncryptedHost, EncryptedUser, EncryptedPass)
                       |
                       v
             [JSON Serialization]
     ([ScriptIgnore] prevents plain text emissions)
                       |
                       v
       [App-Bound AES-256-CBC Wrapping]
  Key = SHA-256(MachineGuid + UserSID + AssemblyGuid + Salt)
     AES-256-CBC + PKCS7 + Unique 16-Byte Cryptographic IV
                       |
                       v
             [Outer DPAPI Envelope]
     ProtectedData.Protect(payload, Salt, CurrentUser)
                       |
                       v
         [Disk Write: Atomic Swap]
  Writes to saved_connections.json.tmp -> Moves to saved_connections.json
  Preserves latest good copy in saved_connections.json.bak
```

---

## 4. Linux Implementation Architecture

The Linux client (`Linux/Debian Based/src/`):
- Built with Python 3 and GTK+ 3 (`PyGObject`).
- Tab management implemented via `chrome_tab_strip.py`.
- RDP session embedding implemented in `rdp_session_embed.py` via FreeRDP (`xfreerdp /v:... /f /smart-sizing /cert:ignore`).
- Storage managed in `connection_manager.py` using PBKDF2-HMAC-SHA256 key derivation from `/etc/machine-id` and user UID, enforcing POSIX `0600` owner permissions.
