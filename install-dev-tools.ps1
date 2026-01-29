# =====================================
# BreadBird Dev Environment Installer
# =====================================

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

Write-Host "=== BreadBird setup starting ===" -ForegroundColor Cyan

# ------------------------
# Helpers
# ------------------------

function Winget-IsInstalled {
    param([string]$Id)
    return (winget list --id $Id --exact | Select-String $Id)
}

function Install-WingetApp {
    param([string]$Id)
    winget install --id $Id --exact --accept-package-agreements --accept-source-agreements
}

function Create-Shortcut {
    param (
        [string]$ShortcutPath,
        [string]$TargetPath
    )

    if (Test-Path $ShortcutPath) { return }

    $wsh = New-Object -ComObject WScript.Shell
    $shortcut = $wsh.CreateShortcut($ShortcutPath)
    $shortcut.TargetPath = $TargetPath
    $shortcut.Save()
}

# ------------------------
# Desktop / BreadBird folder
# ------------------------

$desktop = [Environment]::GetFolderPath("Desktop")
$breadBirdDir = Join-Path $desktop "BreadBird"

if (-not (Test-Path $breadBirdDir)) {
    New-Item -ItemType Directory -Path $breadBirdDir | Out-Null
    Write-Host "📁 Created BreadBird folder on Desktop" -ForegroundColor Green
} else {
    Write-Host "📁 BreadBird folder already exists" -ForegroundColor Green
}

# ------------------------
# 1) Visual Studio Code
# ------------------------

$vscodeId = "Microsoft.VisualStudioCode"
$vscodeExe = "$Env:LOCALAPPDATA\Programs\Microsoft VS Code\Code.exe"
$vscodeShortcut = Join-Path $breadBirdDir "Visual Studio Code.lnk"

if (Winget-IsInstalled $vscodeId) {
    Write-Host "✅ VS Code already installed" -ForegroundColor Green
} else {
    Write-Host "➡ Installing VS Code..." -ForegroundColor Yellow
    Install-WingetApp $vscodeId
}

if (Test-Path $vscodeExe) {
    Create-Shortcut -ShortcutPath $vscodeShortcut -TargetPath $vscodeExe
    Write-Host "🔗 VS Code shortcut added to BreadBird" -ForegroundColor Green
}

# ------------------------
# 2) Godot 4.6 Stable Mono
# ------------------------

$godotUrl = "https://downloads.godotengine.org/?version=4.6&flavor=stable&slug=mono_win64.zip&platform=windows.64"
$installDir = "$Env:ProgramFiles\Godot"
$godotExe = Join-Path $installDir "Godot_v4.6-stable_mono_win64.exe"
$godotShortcut = Join-Path $breadBirdDir "Godot 4.6 Mono.lnk"

if (Test-Path $godotExe) {
    Write-Host "✅ Godot already installed" -ForegroundColor Green
} else {
    Write-Host "➡ Downloading Godot 4.6 Mono..." -ForegroundColor Yellow

    $tmpZip = "$Env:TEMP\godot_mono_4.6.zip"
    Invoke-WebRequest -Uri $godotUrl -OutFile $tmpZip

    if (-not (Test-Path $installDir)) {
        New-Item -ItemType Directory -Path $installDir | Out-Null
    }

    Expand-Archive -Path $tmpZip -DestinationPath $installDir -Force
    Remove-Item $tmpZip -Force

    Write-Host "✅ Godot installed to $installDir" -ForegroundColor Green
}

Create-Shortcut -ShortcutPath $godotShortcut -TargetPath $godotExe
Write-Host "🔗 Godot shortcut added to BreadBird" -ForegroundColor Green

# ------------------------
# 3) .NET SDK 8.0
# ------------------------

$dotnetId = "Microsoft.DotNet.SDK.8"

if (Winget-IsInstalled $dotnetId) {
    Write-Host "✅ .NET SDK 8.0 already installed" -ForegroundColor Green
} else {
    Write-Host "➡ Installing .NET SDK 8.0..." -ForegroundColor Yellow
    Install-WingetApp $dotnetId
}

Write-Host "=== BreadBird setup complete 🐦🍞 ===" -ForegroundColor Cyan
