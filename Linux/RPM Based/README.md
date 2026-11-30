# RDP Shadow - RPM Package Specifications

This directory contains specifications and resources for building RPM packages of **RDP Shadow** for Red Hat Enterprise Linux (RHEL), CentOS, Fedora, Rocky Linux, and AlmaLinux.

---

## 📦 Package Overview

- **Package Name**: `rdp-shadow`
- **Architecture**: `x86_64`
- **Dependencies**:
  - `python3 >= 3.8`
  - `python3-gobject`
  - `gtk3`
  - `freerdp >= 2.0`

---

## 🛠️ Building RPM Package

### Method 1: Using `rpmbuild`
1. Ensure `rpm-build` and development tools are installed:
   ```bash
   sudo dnf install -y rpm-build python3-devel
   ```
2. Build the binary package:
   ```bash
   rpmbuild -ba SPECS/rdp-shadow.spec
   ```

### Method 2: Convert from Debian Package using `alien`
You can also generate an RPM package directly from the stable Debian release:
```bash
sudo dnf install -y alien
sudo alien -r "../Debian Based/Stable/rdp-shadow_1.0.0_amd64.deb"
```

---

## 🚀 Running Without Installation (Portable)
You can run the portable Linux package without installing system packages:
```bash
tar -xzf "../Debian Based/Portable/rdp-shadow-v1.0.0-linux-x64-portable.tar.gz"
cd rdp-shadow-portable
./rdp-shadow-portable.sh
```
