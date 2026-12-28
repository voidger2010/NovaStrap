# Building the NovaStrap Windows installer

This folder creates a normal Windows installer so end users do **not** need Visual Studio Code, Visual Studio, or the .NET SDK.

## One-time build prerequisites
- Windows 10/11 x64
- .NET 8 SDK (only needed by the developer to build the installer)
- Inno Setup 6: https://jrsoftware.org/isinfo.php

## Build
From PowerShell in the project root:
```powershell
Set-ExecutionPolicy -Scope Process Bypass
.\Installer\Build-Installer.ps1
```

The script:
1. Publishes NovaStrap in Release mode as a self-contained, single-file Windows x64 app.
2. Compiles the setup program with Inno Setup 6.
3. Writes `artifacts\NovaStrap-Setup-0.8.0.exe`.

## Give the installer to users
Send only `artifacts\NovaStrap-Setup-0.8.0.exe`. The user runs it, chooses/accepts an install location, and can create a desktop shortcut. They do not need VS Code or .NET installed.

## Notes
- This is a per-user install under `%LOCALAPPDATA%\Programs\NovaStrap`; it does not require administrator privileges.
- The installer registers an uninstall entry in Windows Apps & Features.
- This package is unsigned. Windows SmartScreen may show an unknown-publisher warning until the application is code-signed and reputation is established.
- The Inno Setup script packages the application; it does not download Roblox. Roblox installation remains an in-app workflow.

## v0.8.1 build fix
The project no longer enables Windows Forms. Folder selection uses WPF's native `Microsoft.Win32.OpenFolderDialog`, avoiding the ambiguous `Application` compile error.
