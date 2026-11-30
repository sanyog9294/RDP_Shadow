# RDP Shadow - Debian-Based Linux Client

> **Target Systems**: Debian 10/11/12, Ubuntu 20.04/22.04/24.04 LTS, Linux Mint, Kali Linux, Pop!_OS  
> **Architecture**: amd64 (x86_64)  
> **Version**: v1.0.0  
> **Packages**: Stable Setup (.deb) & Standalone Portable (.tar.gz)

---

## 🚀 Overview

**RDP Shadow (Linux Edition)** is the native Linux port of the RDP Shadow tabbed remote desktop client. It embeds high-performance FreeRDP (`xfreerdp`) sessions directly into a Google Chrome-style tab strip, providing an identical zero-distraction workflow to the Windows client.

---

## 📦 Available Packages

| Package Type | File Location | Installation Method |
| :--- | :--- | :--- |
| **Stable Setup (.deb)** | [`Stable/rdp-shadow_1.0.0_amd64.deb`](Stable/rdp-shadow_1.0.0_amd64.deb) | `sudo apt install ./Stable/rdp-shadow_1.0.0_amd64.deb` |
| **Standalone Portable** | [`Portable/rdp-shadow-v1.0.0-linux-x64-portable.tar.gz`](Portable/rdp-shadow-v1.0.0-linux-x64-portable.tar.gz) | Extract and run `./rdp-shadow-portable.sh` without root |

---

## 🛠️ System Prerequisites

```bash
# Update repositories and install dependencies:
sudo apt update
sudo apt install -y python3 python3-pyqt5 freerdp2-x11 xdotool
```

---

## ⚡ Quick Start

### 1. Installing via .deb Package (Recommended):
```bash
# Direct installation with automatic dependency resolution:
sudo apt install ./Stable/rdp-shadow_1.0.0_amd64.deb

# Launch from application menu or terminal:
rdp-shadow
```

### 2. Running Portable Edition (No Root Required):
```bash
tar -xzf Portable/rdp-shadow-v1.0.0-linux-x64-portable.tar.gz
cd rdp-shadow-v1.0.0-linux-x64-portable
chmod +x rdp-shadow-portable.sh
./rdp-shadow-portable.sh
```

---

## 🔐 Security Features

1. **Local Credential Encryption**:
   - Equivalent to Windows DPAPI `CurrentUser` scope.
   - Derives a 256-bit PBKDF2 encryption key using `/etc/machine-id` and the user's UID.
   - Stored in `~/.config/rdp-shadow/connections.json` with strict POSIX permissions (`chmod 600`).
2. **20-Second Automatic Clipboard Wipe**:
   - Passwords copied from the UI trigger a background timer (`QTimer`) that zeroes the system clipboard after 20 seconds.
3. **GPO Password Auto-Type Assist (`Ctrl+Shift+P`)**:
   - Injects simulated keystrokes directly into the active X11 window using `xdotool` to bypass Group Policy password submission restrictions.

---

## 🔨 Building from Source

```bash
# Build both Debian (.deb) and Portable packages:
make all

# Or using Python:
python3 build_deb.py
python3 build_portable.py
```
