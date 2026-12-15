$ErrorActionPreference = "Stop"

$projectPath = Join-Path $PSScriptRoot "OpenCut.Desktop.csproj"
$outputPath = Join-Path $PSScriptRoot "publish"

dotnet publish $projectPath `
    --configuration Release `
    --runtime win-x64 `
    --self-contained true `
    -p:PublishSingleFile=true `
    -p:IncludeNativeLibrariesForSelfExtract=true `
    -p:EnableCompressionInSingleFile=true `
    --output $outputPath

if ($LASTEXITCODE -ne 0) {
    throw "OpenCut publish failed with exit code $LASTEXITCODE."
}

$executablePath = Join-Path $outputPath "OpenCut.exe"
if (-not (Test-Path $executablePath)) {
    throw "The published OpenCut.exe was not created."
}

$startMenuPath = Join-Path $env:APPDATA "Microsoft\Windows\Start Menu\Programs"
New-Item -ItemType Directory -Path $startMenuPath -Force | Out-Null
$startMenuShortcutPath = Join-Path $startMenuPath "OpenCut.lnk"
$desktopPath = [Environment]::GetFolderPath("Desktop")
$desktopShortcutPath = Join-Path $desktopPath "OpenCut.lnk"
$shell = New-Object -ComObject WScript.Shell

foreach ($shortcutPath in @($startMenuShortcutPath, $desktopShortcutPath)) {
    $shortcut = $shell.CreateShortcut($shortcutPath)
    $shortcut.TargetPath = $executablePath
    $shortcut.WorkingDirectory = $outputPath
    $shortcut.Description = "OpenCut video editor"
    $shortcut.IconLocation = "$(Join-Path $PSScriptRoot 'OpenCut.ico'),0"
    $shortcut.Save()
}

Write-Output "OpenCut executable: $executablePath"
Write-Output "Start Menu shortcut: $startMenuShortcutPath"
Write-Output "Desktop shortcut: $desktopShortcutPath"
