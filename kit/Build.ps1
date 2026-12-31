param([string]$SourceDir="$env:LOCALAPPDATA\Programs\LoLHub")
$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
if(Test-Path bundle){throw 'Use a fresh extraction folder.'}
.\Icon.ps1
Copy-Item assets\RiftShelf.ico .
.\Prepare.exe $SourceDir "$PSScriptRoot\bundle"
if($LASTEXITCODE){throw 'Unsupported installation or incomplete runtime. Check LoLHub 1.0.1.'}
& (Join-Path ([Environment]::GetFolderPath('ProgramFilesX86')) 'Inno Setup 6\ISCC.exe') /Q Setup.iss
if($LASTEXITCODE){throw 'Packaging failed'}
Get-FileHash out\RiftShelf-1.0-Setup.exe
