# RDP Shadow - Windows Client

The Windows implementation of **RDP Shadow** is written in C# targeting **.NET Framework 4.8** with high-dpi Windows Forms, Win32 P/Invoke, and native Microsoft Remote Desktop ActiveX COM interop.

---

## 📂 Project Structure

```
Windows/
├── Controls/               # Custom controls (ChromeTabStrip, SmoothDataGridView, etc.)
├── Forms/                  # Form windows and dialogs (MainForm, RdpSessionPanel, etc.)
├── Models/                 # Entities (SavedConnection, RemoteSession, Enums)
├── Native/                 # P/Invoke definitions (WtsApi32, InputSimulator)
├── Properties/             # Assembly metadata and resources
├── Resources/              # Visual assets, branding icons, and graphics
├── Services/               # Persistence, encryption, shadow, and session management
├── lib/                    # Interop COM libraries (AxMSTSCLib.dll, MSTSCLib.dll)
├── Releases/               # Production binaries
│   ├── Portable/           # Standalone single-file executable
│   └── Stable/             # Inno Setup 6 installer wizard (.exe)
├── app.ico                 # Application high-resolution icon
├── app.manifest            # DPI awareness, Windows 10/11 compatibility manifest
├── installer.iss           # Inno Setup 6 compilation script
├── Program.cs              # Application entry point with exception handling
├── RDPShadow.csproj        # Visual Studio MSBuild C# project
└── RDPShadow.sln           # Visual Studio solution file
```

---

## 🛠️ Compilation & Packaging

### 1. Build via MSBuild (Release x64)
```powershell
& "C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\amd64\MSBuild.exe" RDPShadow.csproj /p:Configuration=Release /t:Build
```

### 2. Compile Setup Wizard (Inno Setup 6)
```powershell
& "C:\Users\username\AppData\Local\Programs\Inno Setup 6\ISCC.exe" installer.iss
```
Generates `Releases/Stable/RDP_Shadow_v1.0.0_Setup_x64_AMD.exe`.
