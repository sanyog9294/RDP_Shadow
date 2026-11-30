# Changelog

All notable changes to **RDP Shadow** are documented in this file.
The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/), and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

---

## [1.0.0] - 2026-11-29

### 🚀 Major Release & Initial Production Launch

#### Tabbed Remote Desktop & Core Architecture
* **Single-Window Tabbed Interface**: Embeds unlimited remote desktop sessions directly inside Google Chrome-style tabs utilizing the Microsoft ActiveX RDP Client control (`AxMsRdpClient7NotSafeForScripting` / `AxMsRdpClient9NotSafeForScripting`).
* **Interactive ChromeTabStrip**:
  - Drag-and-drop tab reordering with smooth real-time animation.
  - Horizontal overflow scroll navigation with auto-detecting directional buttons.
  - Slim, modern 28px height with Windows/Remote Desktop Blue active gradient.
  - Optical vector iconography for Home (`DrawHomeIcon`) and computer monitors (`DrawComputerIcon`) with 0.5px sub-pixel vertical alignment.
* **Smart Sizing & Zero-Lag Streaming**:
  - Auto-Fit screen resolution dynamically adapts remote display dimensions to the active tab geometry.
  - Default Low Quality configuration (16-bit color, disabled wallpaper/animations, local bitmap caching, RDP compression) for lag-free performance over WAN/VPN.
* **Permanent Home Tab**:
  - Device list with live search, sorting, double-click to connect, and right-click context menu (Connect, Edit, Duplicate, Delete).
  - Quick connect omnibox supporting instant IP or hostname entry.
  - Interactive information footer with About, Help, and Support panels.
  - `Connect All` batch button to launch all saved sessions simultaneously in separate tabs.

#### Live Remote Session Shadowing
* **View & Control Modes**:
  - **Shadow View**: Non-intrusive observation mode for training and compliance monitoring without remote user interruption.
  - **Shadow Control**: Interactive collaborative session control for IT helpdesk diagnostics.
* **No-Consent Automation**: Native toggle for `/noConsentPrompt` for authorized enterprise administrative sessions.
* **GPO Helper Assistant**: Interactive diagnostic dialog to inspect and configure Windows Remote Desktop Shadowing Group Policies via registry.

#### Advanced Terminal Session Manager
* **Native WTS API Integration**: Connects via `wtsapi32.dll` (`WTSEnumerateSessions`, `WTSQuerySessionInformation`, `WTSDisconnectSession`, `WTSLogoffSession`, `WTSSendMessage`) with automatic fallback to Windows CLI tools (`quser`, `query session`, `tsdiscon`, `logoff`, `msg`).
* **Session Actions**: One-click remote session disconnection, termination/logoff, and customizable alert messaging.

#### Enterprise Security & Anti-Infostealer Hardening
* **Dual-Layer App-Bound Hardware Storage**:
  - Field-level Windows DPAPI CurrentUser encryption for `Name`, `Host`, `Username`, `Password`, and `Notes`.
  - Outer AES-256-CBC hardware-bound envelope derived from `MachineGuid` + `UserSID` + `AssemblyGuid` with `RDPS_APPBOUND_V1:` signature.
  - **Zero Plaintext on Disk**: No readable IP addresses, server names, or credentials in `%APPDATA%\RDPShadow\saved_connections.json`.
* **Memory Hygiene & Active Zeroization**: Decrypted passwords in unmanaged COM memory (`ClearTextPassword`) are immediately wiped and zeroed out upon successful connection.
* **Foreground Focus Verification**: Keystroke injection (`PastePassword`) verifies that RDP Shadow holds the active foreground window before transmitting scan codes.
* **Clipboard Privacy**: Excluded from Windows 10/11 Clipboard History (`CanIncludeInClipboardHistory=0`) and Cloud Sync (`CanUploadToCloudClipboard=0`), with automatic 20-second clipboard wipe.
* **Process Lifecycle & Exit Hygiene**: `OnFormClosed` enforces `Environment.Exit(0)` to prevent native unmanaged COM threads (`mstscax.dll`) from lingering as zombie processes in RAM.
* **Input Injection Defense**: Server hostnames strictly validated against regex `^[a-zA-Z0-9_\-\.:\[\]]+$`; all system utilities invoked via absolute System32 paths.

#### Packaging & Distribution
* **Dual-Mode Windows Setup Installer (Inno Setup 6)**:
  - Scope selection page directly inside wizard: Per-User (`%LOCALAPPDATA%`, no admin rights) vs All-Users (`C:\Program Files`, UAC elevated).
  - Active process auto-termination on install and uninstall.
  - Clean uninstaller cleans all application files while strictly preserving `saved_connections.json`.
* **Portable Windows Binary**: Standalone x64 single executable.
* **Cross-Platform Linux Client (GTK3 / FreeRDP)**:
  - Native Debian package (`.deb`) with desktop icon and menu registration.
  - Standalone Linux portable bundle (`.tar.gz`).
  - POSIX file permission enforcement (`0600`) and machine-bound PBKDF2-HMAC-SHA256 encryption.

#### Certification
* **Security Audit**: Scored **100/100 (Grade: A+)** with official Executive PDF Report.
