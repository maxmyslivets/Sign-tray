# Build script for Sign Tray installer
# Requires: .NET 8 SDK, Inno Setup 6

$ProjectDir = "C:\Projects\sign-tray"
$SolutionFile = Join-Path $ProjectDir "SignTray\SignTray.csproj"
$IssFile = Join-Path $ProjectDir "installer.iss"
$IsccPath = "C:\Program Files (x86)\Inno Setup 6\ISCC.exe"

Write-Host "=== Sign Tray - build installer ===" -ForegroundColor Cyan

Write-Host "[1/2] Publishing Release build..." -ForegroundColor Yellow
dotnet publish $SolutionFile -c Release -f net8.0-windows --output "bin\Release\net8.0-windows\publish"
if ($LASTEXITCODE -ne 0) {
    Write-Host "Publish failed!" -ForegroundColor Red
    exit 1
}
Write-Host "  Done" -ForegroundColor Green

Write-Host "[2/2] Compiling Inno Setup installer..." -ForegroundColor Yellow
if (-not (Test-Path $IsccPath)) {
    Write-Host "Error: Inno Setup 6 not found at $IsccPath" -ForegroundColor Red
    exit 1
}

& $IsccPath $IssFile
if ($LASTEXITCODE -ne 0) {
    Write-Host "Installer compilation failed!" -ForegroundColor Red
    exit 1
}

$InstallerPath = Join-Path $ProjectDir "installer\SignTray_Setup.exe"
if (Test-Path $InstallerPath) {
    $size = [math]::Round((Get-Item $InstallerPath).Length / 1MB, 1)
    Write-Host "Done: $InstallerPath ($size MB)" -ForegroundColor Green
} else {
    Write-Host "Installer not found: $InstallerPath" -ForegroundColor Red
    exit 1
}