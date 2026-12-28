$ErrorActionPreference = "Stop"
$project = Join-Path $PSScriptRoot "..\NovaStrap.csproj"
$project = [System.IO.Path]::GetFullPath($project)
$root = Split-Path $project -Parent
$publish = Join-Path $root "publish"
$artifacts = Join-Path $root "artifacts"

Write-Host "Publishing NovaStrap as a self-contained Windows x64 app..."
if (Test-Path $publish) { Remove-Item $publish -Recurse -Force }
if (Test-Path $artifacts) { Remove-Item $artifacts -Recurse -Force }
New-Item -ItemType Directory -Force -Path $publish | Out-Null
New-Item -ItemType Directory -Force -Path $artifacts | Out-Null

dotnet publish $project -c Release -r win-x64 --self-contained true `
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true `
  -p:EnableCompressionInSingleFile=true -o $publish

if ($LASTEXITCODE -ne 0) { throw "dotnet publish failed." }

$iscc = Get-Command ISCC.exe -ErrorAction SilentlyContinue
if (-not $iscc) {
  $candidates = @(
    "$env:ProgramFiles(x86)\Inno Setup 6\ISCC.exe",
    "$env:ProgramFiles\Inno Setup 6\ISCC.exe"
  )
  $isccPath = $candidates | Where-Object { Test-Path $_ } | Select-Object -First 1
} else {
  $isccPath = $iscc.Source
}

if (-not $isccPath) {
  Write-Host ""
  Write-Host "Publish succeeded. Install Inno Setup 6, then compile Installer\NovaStrap.iss."
  Write-Host "Published app files are in: $publish"
  exit 0
}

$iss = Join-Path $PSScriptRoot "NovaStrap.iss"
& $isccPath $iss
if ($LASTEXITCODE -ne 0) { throw "Inno Setup compilation failed." }

Write-Host ""
Write-Host "Installer created in: $artifacts"
Get-ChildItem $artifacts
