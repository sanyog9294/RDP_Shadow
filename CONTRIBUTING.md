# Contributing to RDP Shadow

Thank you for your interest in contributing to **RDP Shadow**! We welcome bug reports, feature suggestions, architectural improvements, and code contributions.

---

## Code of Conduct

All contributors are expected to uphold a welcoming, respectful, and harassment-free environment for everyone. Please read our [Code of Conduct](CODE_OF_CONDUCT.md) before participating in our community.

---

## How Can I Contribute?

### 1. Reporting Bugs
- Before submitting an issue, search existing issues to see if the problem has already been reported.
- When filing a bug, include:
  - Operating System version (e.g. Windows 11 23H2 x64, Ubuntu 24.04 LTS).
  - Version of RDP Shadow (e.g. v1.0.0).
  - Clear, step-by-step instructions to reproduce the behavior.
  - Expected vs. actual behavior.
  - Relevant log snippets or screenshots (ensure any sensitive IP addresses or credentials are redacted).

### 2. Suggesting Features
- Open a feature request issue describing the use case, why this capability is valuable, and how you envision the user experience.

### 3. Submitting Pull Requests (PRs)
- Fork the repository and create a branch from `main`:
  ```bash
  git checkout -b feature/your-feature-name
  ```
- Keep pull requests focused on a single logical change or bug fix.
- Follow existing coding style and formatting conventions:
  - C# .NET: Follow standard C# conventions, 4 spaces indent, PascalCase for classes and public methods, camelCase for local variables.
  - Double buffering: Ensure any new WinForms controls support double buffering (`OptimizedDoubleBuffer`, `AllPaintingInWmPaint`) to prevent visual repainting flicker.
  - Security discipline: Never store passwords, usernames, or IPs in plain text. Always map models through `CredentialEncryptor` with `[ScriptIgnore]`.
  - Disposing GDI resources: Always wrap `Pen`, `Brush`, `Font`, and `GraphicsPath` in `using` statements to prevent unmanaged GDI leaks.
- Ensure the project compiles with **0 warnings and 0 errors**:
  ```powershell
  & "MSBuild.exe" Windows/RDPShadow.csproj /p:Configuration=Release /t:Build
  ```
- Submit the pull request against the `main` branch with a clear description of the change and testing performed.

---

## Development Setup

### Windows Development:
- Visual Studio 2019/2022/v18 with `.NET desktop development` workload.
- Target Framework: `.NET Framework 4.8` (AnyCPU / x64 compatible).
- Solution: `Windows/RDPShadow.sln`.

### Linux Development:
- Python 3.8+, GTK 3, PyGObject, FreeRDP 2/3.
- Source: `Linux/Debian Based/src/`.

---

## Legal & Licensing

By contributing to RDP Shadow, you agree that your contributions will be licensed under the project's [MIT License](LICENSE).
