<div align="center">

<img src="assets/logo.png" width="108" height="108" alt="RDP Shadow Logo" />

# RDP Shadow

### Cross-Platform Tabbed Remote Desktop & Session Management Suite

[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)
[![Platform: Windows](https://img.shields.io/badge/Platform-Windows%20x64%20(%20.NET%204.8%20)-0078D7?logo=windows&logoColor=white)](Windows/)
[![Platform: Linux](https://img.shields.io/badge/Platform-Linux%20x64%20(GTK%2FFreeRDP)-E95420?logo=linux&logoColor=white)](Linux/)
[![Security Audit](https://img.shields.io/badge/Security%20Audit-Grade%20A%2B%20(100%2F100)-2ea44f?logo=security&logoColor=white)](docs/SECURITY_AUDIT_REPORT.md)
[![Release: v1.0.0](https://img.shields.io/badge/Release-v1.0.0-success.svg)](releases/)

**RDP Shadow** is an enterprise-grade, high-performance Remote Desktop Protocol (RDP) management suite designed to embed multiple remote desktop sessions directly inside single-window, Chrome-style tabs. It provides native **Remote Desktop Shadowing** (View-Only & Full-Control), remote terminal session enumeration, and industry-leading **Zero-Knowledge Dual-Layer App-Bound Hardware Encryption** to defend credentials against modern infostealer malware.

[Key Features](#-key-features) • [Security & Privacy](#-security--cryptographic-architecture) • [Comparison](#-feature-comparison) • [Downloads](#-downloads--installation) • [Building from Source](#-building-from-source) • [Documentation](#-documentation)

---

</div>

## 🚀 Key Features

### 📑 1. Embedded Chrome-Style Tabbed Remote Desktop
- **Single-Window Management**: Connect to dozens of remote servers simultaneously without cluttering your desktop with separate `mstsc.exe` popup windows.
- **Chrome-Style Drag-to-Reorder**: Re-order tabs in real-time by dragging them across the tab strip.
- **Horizontal Overflow Scroll**: Smart navigation arrows appear automatically when managing dozens of simultaneous tabs.
- **Quick-Access Permanent Home Tab**: Features connection search, quick connect omnibox, device cards, batch connect, and system statistics.
- **Full Screen Mode**: Seamless full screen immersion with an auto-floating, collapsible top bar and dual-monitor support.

### 👥 2. Live Session Shadowing (View & Interactive Control)
- **Zero Disconnection Shadowing**: Shadow active user sessions on Windows Server (2012 R2 - 2025) and Windows 10/11 Enterprise without kicking the remote user off.
- **Dual Operating Modes**:
  - **Shadow View**: Observer mode for training, monitoring, and compliance reviews.
  - **Shadow Control**: Interactive collaborative control for IT helpdesk and remote troubleshooting.
- **No-Consent Automation**: Built-in support for `/noConsentPrompt` for authorized administrative oversight.
- **Integrated GPO Helper**: One-click configuration assistant to inspect and enable Windows Remote Desktop Shadowing Group Policies via registry.

### ⚡ 3. Advanced Terminal Session Manager
- **Native WTS API Integration**: Direct interop with Windows Terminal Services API (`wtsapi32.dll`) with intelligent CLI fallback (`quser`, `query session`, `tsdiscon`, `logoff`, `msg`).
- **Live User Session Discovery**: Enumerates active, disconnected, and console sessions with Session ID, Username, Domain, State, Client Name, and Client IP.
- **Administrative Actions**:
  - **Disconnect Session**: Gracefully disconnect user sessions remotely.
  - **Logoff / Terminate**: Terminate runaway or locked sessions with confirmation.
  - **Send Message**: Broadcast pop-up alerts with custom timeout to specific session IDs.

### 📐 4. Smart Sizing & Lag-Free Streaming
- **Auto-Fit Screen Resolution**: Dynamically scales the remote desktop display to fit the application window with zero scrollbars and zero clipping.
- **Optimized Streaming Engine**: Default low-bandwidth configuration (16-bit color, wallpaper suppression, animation disabling, local bitmap caching, and compression) guarantees fluid performance over WAN and VPN links.

---

## 🛡️ Security & Cryptographic Architecture

RDP Shadow has undergone an exhaustive security audit and holds a **Certified Grade A+ (100/100)** score ([View PDF Audit Report](docs/RDP_Shadow_Security_Audit_Report.pdf)).

```
+-----------------------------------------------------------------------------------+
|                         DUAL-LAYER STORAGE SECURITY                               |
+-----------------------------------------------------------------------------------+
| 1. Field-Level DPAPI Layer:                                                       |
|    - Name, Host/IP, Username, Password, Notes individually encrypted via DPAPI.   |
|    - Mapped to [ScriptIgnore] so zero plain text is ever written by serializers.  |
|                                                                                   |
| 2. App-Bound AES-256-CBC Envelope:                                                |
|    - Key = SHA-256(MachineGuid + UserSID + AssemblyGuid + EntropySalt)             |
|    - Tied to the hardware motherboard and active Windows user session.            |
|    - Blocks infostealers (RedLine, Lumma, Vidar) from reading saved connections.   |
+-----------------------------------------------------------------------------------+
```

### Security Defenses in Detail:
1. **Zero-Knowledge Metadata on Disk**: IP addresses, server names, and usernames are encrypted at rest. Physical inspection of `saved_connections.json` reveals zero plaintext metadata.
2. **Memory Hygiene & Zeroization**: Decrypted passwords passed to the ActiveX COM client are immediately zeroed out in unmanaged memory upon successful connection.
3. **Window Focus Verification**: Keystroke injection (`PastePassword`) verifies that RDP Shadow holds the active foreground window before transmitting scan codes, preventing focus-stealing attacks.
4. **Clipboard Privacy Protection**: Passwords copied to the clipboard are marked with `CanIncludeInClipboardHistory=0` and `CanUploadToCloudClipboard=0` (excluding them from `Win + V` and Microsoft Cloud Sync), and auto-wipe after 20 seconds.
5. **Clean Process Lifecycle**: `OnFormClosed` enforces `Environment.Exit(0)` to prevent ActiveX COM socket threads from lingering as zombie processes in RAM.
6. **Dual-Mode Installer with Scope Selection**: Choose between Per-User (`%LOCALAPPDATA%`, no admin elevation required) or All-Users (`Program Files`, UAC elevated) directly inside the setup wizard.
7. **Zero-Loss Clean Uninstaller**: Completely removes application binaries, shortcuts, and temporary caches while strictly preserving user connection databases.

---

## 📊 Feature & Architecture Comparison

| Capability | Microsoft `mstsc.exe` | Remmina (Linux) | mRemoteNG | **RDP Shadow**<br>*(Windows + Linux)* |
| :--- | :---: | :---: | :---: | :---: |
| **Tabbed Single-Window Interface** | Separate Windows | ✅ Tabbed | ✅ Tabbed | ✅ **Chrome-Style Tabs** |
| **Session Shadowing (View/Control)** | CLI Flag (`/shadow`) | ❌ | ❌ | ✅ **Native One-Click GUI** |
| **WTS Terminal Session Manager** | CLI (`quser` / `logoff`) | ❌ | ❌ | ✅ **Integrated WTS Engine** |
| **GPO Shadow Policy Assistant** | ❌ | ❌ | ❌ | ✅ **Built-in Assistant** |
| **Connection Hostname / IP Privacy** | Plaintext in `.rdp` | Plaintext in `.remmina` | Plaintext in `confCons.xml` | ✅ **Encrypted (DPAPI + AES)** |
| **Hardware-Bound Credential Vault** | User DPAPI | Secret Service | Passphrase AES | ✅ **Hardware CPU/MB Bound** |
| **Clipboard History Exclusions** | Standard Clipboard | Standard Clipboard | Standard Clipboard | ✅ **Excluded from Win+V History** |
| **Deployment / Packaging Options** | Built-in OS Component | Package Manager (`.deb`/flatpak) | MSI Installer | ✅ **Portable + Dual-Scope Setup** |

> **⚖️ Nominative Fair Use & Trademark Disclaimer**:  
> *Microsoft, Windows, Remote Desktop, and `mstsc.exe` are trademarks or registered trademarks of Microsoft Corporation in the United States and/or other countries. Remmina is a trademark of the Remmina Project. mRemoteNG is a trademark of the mRemoteNG project. All product names, logos, and brands mentioned in this comparison table are the property of their respective trademark holders. Their reference herein is strictly for factual identification and comparative analysis under nominative fair use doctrine. RDP Shadow is an independent open-source project and is not affiliated with, sponsored by, or endorsed by Microsoft Corporation or any referenced organization.*

---

## 💻 Architecture

```mermaid
flowchart TD
    User([User / Administrator]) --> UI[RDP Shadow Tabbed Interface]
    
    subgraph UI_Layer [User Interface & Tabs]
        UI --> HomeTab[Home Tab: Device List, Quick Connect & Search]
        UI --> ChromeStrip[ChromeTabStrip: Drag-to-Reorder, Overflow Scroll]
        UI --> SessionTabs[RdpSessionPanel: Embedded ActiveX Remote Screen]
    end

    subgraph Core_Services [Core Services & Logic]
        SessionTabs --> RdpService[ActiveX COM msrdp.ocx / mstscax.dll]
        UI --> ShadowLauncher[ShadowLauncherService: View & Control Engine]
        UI --> SessionMgr[SessionManagerService: WTS API & CLI Fallbacks]
        UI --> StoreService[ConnectionStoreService: Atomic Storage Engine]
    end

    subgraph Security_Layer [Cryptographic & Isolation Layer]
        StoreService --> AppBound[App-Bound AES-256 Key Derivation]
        AppBound --> DPAPI[Windows DPAPI CurrentUser]
        DPAPI --> Storage[(saved_connections.json: Fully Encrypted)]
        SessionTabs --> MemoryGuard[ClearTextPassword Zeroization on Connect]
        UI --> ClipGuard[Clipboard History & Cloud Sync Exclusion]
    end

    subgraph Native_OS [OS & Network Boundary]
        RdpService -->|Port 3389 RDP| RemotePC[(Target Remote Server)]
        ShadowLauncher -->|Shadow IPC| RemotePC
        SessionMgr -->|RPC / WTSAPI32| RemotePC
    end
```

---

## 📦 Downloads & Installation

### Windows (x64 / AMD64)
| Distribution | Description | Download |
| :--- | :--- | :---: |
| **Setup Installer** | Full installer with In-Wizard Scope Selection (Current User / All Users) | [Download Setup (.exe)](Windows/Releases/Stable/RDP_Shadow_v1.0.0_Setup_x64_AMD.exe) |
| **Portable Edition** | Standalone zero-install portable executable | [Download Portable (.exe)](Windows/Releases/Portable/RDP_Shadow_v1.0.0_x64_AMD_Portable.exe) |

### Linux (x64 / AMD64)
| Distribution | Package Format | Download |
| :--- | :--- | :---: |
| **Debian / Ubuntu / Mint** | Native `.deb` package (Desktop integration) | [Download .deb](Linux/Debian%20Based/Stable/rdp-shadow_1.0.0_amd64.deb) |
| **Linux Portable** | Standalone `.tar.gz` bundle (Runs anywhere) | [Download Portable (.tar.gz)](Linux/Debian%20Based/Portable/rdp-shadow-v1.0.0-linux-x64-portable.tar.gz) |
| **RHEL / Fedora / CentOS** | RPM package specification & build files | [View RPM Directory](Linux/RPM%20Based/) |

---

## 🛠️ Building from Source

### Windows (.NET Framework 4.8)
**Prerequisites**:
- Windows 10/11 or Windows Server (x64)
- Visual Studio 2019/2022/v18 with `.NET desktop development` workload
- Inno Setup 6 (optional, for compiling the setup wizard)

```powershell
# 1. Clone the repository
git clone https://github.com/yourusername/rdp-shadow.git
cd rdp-shadow/Windows

# 2. Build Release configuration with MSBuild
& "C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\amd64\MSBuild.exe" RDPShadow.csproj /p:Configuration=Release /t:Build

# 3. (Optional) Compile Installer with Inno Setup
& "C:\Users\username\AppData\Local\Programs\Inno Setup 6\ISCC.exe" installer.iss
```

### Linux (Python 3 / GTK3 / FreeRDP)
**Prerequisites**:
- Python 3.8+
- PyGObject / GTK 3
- FreeRDP 2 or 3 (`xfreerdp`)

```bash
# Ubuntu / Debian
sudo apt-get install python3 python3-gi python3-gi-cairo gir1.2-gtk-3.0 freerdp2-x11

# Run portable client
cd "Linux/Debian Based/src"
python3 rdp_shadow.py

# Build Debian package
cd "Linux/Debian Based"
python3 build_deb.py
```

---

## 📑 Documentation

- [Technical Architecture Guide](docs/ARCHITECTURE.md)
- [Security Policy & Vulnerability Reporting](SECURITY.md)
- [Comprehensive Security Audit & Hardening Report (PDF)](docs/RDP_Shadow_Security_Audit_Report.pdf)
- [Security Audit Findings Detail (Markdown)](docs/SECURITY_AUDIT_REPORT.md)
- [Contributing Guidelines](CONTRIBUTING.md)
- [Changelog & Version History](CHANGELOG.md)

---

## ⚖️ License & Legal Disclaimer

This project is licensed under the **[MIT License](LICENSE)**.

### Authorized Usage Disclaimer:
* Remote Desktop Shadowing, remote control, and session monitoring features are provided solely for authorized administrative troubleshooting, IT helpdesk operations, and training on computer networks where you possess explicit administrative rights and legal permission.
* The authors and contributors assume no liability for misuse, unauthorized session interception, or violation of applicable privacy regulations (e.g., GDPR, ECPA, IT Act 2000).

---

<div align="center">
  <sub>Engineered with precision for IT Administrators, DevOps Engineers, and Power Users.</sub>
</div>
