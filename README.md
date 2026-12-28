# NovaStrap v0.8.1 — N branding fix

The previous placeholder icon was a stylized angular mark that could read as a V at small sizes.
This update replaces it with a clearly recognizable geometric **N** and uses the same icon for:
- the Windows application executable;
- the Inno Setup installer;
- the installed app shortcut (through the app executable icon).

## Rebuild
From the project root:
```powershell
dotnet publish .\NovaStrap.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true -o .\publish
```
Then compile the installer:
```powershell
& "$env:ProgramFiles\Inno Setup 7\ISCC.exe" ".\Installer\NovaStrap.iss"
```
The setup output is written to `artifacts`.
