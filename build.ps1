$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
$framework=Join-Path $env:windir 'Microsoft.NET\Framework64\v4.0.30319'
$version=(Get-Content VERSION -Raw).Trim()
if($version -notmatch '^\d+\.\d+\.\d+$'){throw 'Invalid version'}
[void][IO.Directory]::CreateDirectory("$PSScriptRoot\out")
Add-Type -AssemblyName System.Drawing
[void][IO.Directory]::CreateDirectory("$PSScriptRoot\assets")
$b=New-Object Drawing.Bitmap 64,64
$g=[Drawing.Graphics]::FromImage($b)
$g.Clear([Drawing.Color]::FromArgb(16,25,40))
foreach($i in 0..2){$g.FillRectangle([Drawing.Brushes]::Turquoise,10,(12+16*$i),(44-9*$i),9)}
$f=[IO.File]::Create("$PSScriptRoot\assets\RiftShelf.ico")
[Drawing.Icon]::FromHandle($b.GetHicon()).Save($f)
$f.Dispose()
$g.Dispose()
$b.Dispose()
$refs=@('System','System.Core','System.Windows.Forms','System.Drawing','System.Web.Extensions','System.Security','WPF\UIAutomationClient','WPF\UIAutomationTypes','WPF\WindowsBase')|ForEach-Object {"/r:$framework\$_.dll"}
$source=Get-ChildItem src -Filter '*.cs' | ForEach-Object {$_.FullName}
& "$framework\csc.exe" /nologo /target:winexe /platform:x64 /optimize+ /codepage:65001 /out:out\RiftShelf.exe /win32icon:assets\RiftShelf.ico @refs @source
if($LASTEXITCODE){throw 'Compile failed'}
$run=Start-Process -FilePath "$PSScriptRoot\out\RiftShelf.exe" -ArgumentList '--self-test' -Wait -PassThru -WindowStyle Hidden
if($run.ExitCode -ne 0){throw 'Local self-tests failed'}
Get-Content out\tests.txt
$compiler=Join-Path ([Environment]::GetFolderPath('ProgramFilesX86')) 'Inno Setup 6\ISCC.exe'
if(!(Test-Path $compiler)){throw 'Install Inno Setup 6'}
& $compiler /Q "/DVersion=$version" setup.iss
if($LASTEXITCODE){throw 'Installer failed'}
$name="RiftShelf-$version-Setup.exe"
"$((Get-FileHash "out\$name").Hash.ToLowerInvariant())  $name" | Set-Content out\SHA256SUMS.txt -Encoding ascii
Get-Content out\SHA256SUMS.txt

