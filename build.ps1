$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
$framework=Join-Path $env:windir 'Microsoft.NET\Framework64\v4.0.30319'
$version=(Get-Content VERSION -Raw).Trim()
if($version -notmatch '^\d+\.\d+\.\d+$'){throw 'Invalid version'}
[void][IO.Directory]::CreateDirectory("$PSScriptRoot\out")
Add-Type -AssemblyName System.Drawing
[void][IO.Directory]::CreateDirectory("$PSScriptRoot\assets")
$sizes=16,20,24,32,40,48,64,96,128,256
$images=@()
foreach($n in $sizes){
 $b=New-Object Drawing.Bitmap 512,512
 $g=[Drawing.Graphics]::FromImage($b)
 $g.SmoothingMode='AntiAlias'
 $path=New-Object Drawing.Drawing2D.GraphicsPath
 foreach($corner in @(@(4,4,180),@(308,4,270),@(308,308,0),@(4,308,90))){
  $path.AddArc($corner[0],$corner[1],200,200,$corner[2],90)
 }
 $path.CloseFigure()
 $rect=[Drawing.Rectangle]::new(0,0,512,512)
 function GradientBrush($a,$z){
  [Drawing.Drawing2D.LinearGradientBrush]::new($rect,[Drawing.ColorTranslator]::FromHtml($a),[Drawing.ColorTranslator]::FromHtml($z),65.0)
 }
 $bg=GradientBrush '#162944' '#060B1A'
 $g.FillPath($bg,$path)
 $fg=GradientBrush '#92FFEE' '#1ED8D6'
 $side=GradientBrush '#6CCFFF' '#6262FF'
 function Facet($brush,[int[]]$xy){
  $points=for($j=0;$j -lt $xy.Length;$j+=2){[Drawing.Point]::new($xy[$j],$xy[$j+1])}
  $g.FillPolygon($brush,[Drawing.Point[]]$points)
 }
 Facet $fg @(256,37,445,145,445,210,256,106,67,210,67,145)
 Facet $side @(67,240,126,207,126,334,226,392,226,461,67,369)
 Facet $side @(445,240,386,207,386,334,286,392,286,461,445,369)
 Facet $fg @(149,196,207,164,256,262,305,164,363,196,256,379)
 $small=[Drawing.Bitmap]::new($b,$n,$n)
 $stream=[IO.MemoryStream]::new()
 $small.Save($stream,[Drawing.Imaging.ImageFormat]::Png)
 $images+=,($stream.ToArray())
 foreach($item in @($small,$stream,$path,$fg,$side,$bg,$g,$b)){$item.Dispose()}
}
$writer=[IO.BinaryWriter]::new([IO.File]::Create("$PSScriptRoot\assets\HexVault.ico"))
try{
 $writer.Write([uint16]0);$writer.Write([uint16]1);$writer.Write([uint16]$sizes.Length)
 $offset=6+16*$sizes.Length
 for($i=0;$i -lt $sizes.Length;$i++){
  $dim=[byte]($sizes[$i]%256)
  $writer.Write([byte[]]@($dim,$dim,0,0))
  $writer.Write([uint16]1);$writer.Write([uint16]32)
  $writer.Write([int]$images[$i].Length);$writer.Write([int]$offset)
  $offset+=$images[$i].Length
 }
 foreach($png in $images){$writer.Write([byte[]]$png)}
}finally{$writer.Dispose()}
& "$PSScriptRoot\ranks.ps1"
$refs=@('System','System.Core','System.Windows.Forms','System.Drawing','System.Web.Extensions','System.Security','WPF\UIAutomationClient','WPF\UIAutomationTypes','WPF\WindowsBase')|ForEach-Object {"/r:$framework\$_.dll"}
$source=Get-ChildItem src -Filter '*.cs' | ForEach-Object {$_.FullName}
& "$framework\csc.exe" /nologo /target:winexe /platform:x64 /optimize+ /codepage:65001 /out:out\HexVault.exe /win32icon:assets\HexVault.ico @refs @source
if($LASTEXITCODE){throw 'Compile failed'}
$run=Start-Process -FilePath "$PSScriptRoot\out\HexVault.exe" -ArgumentList '--self-test' -Wait -PassThru -WindowStyle Hidden
if($run.ExitCode -ne 0){throw 'Local self-tests failed'}
Get-Content out\tests.txt
$compiler=Join-Path ([Environment]::GetFolderPath('ProgramFilesX86')) 'Inno Setup 6\ISCC.exe'
if(!(Test-Path $compiler)){throw 'Install Inno Setup 6'}
& $compiler /Q "/DVersion=$version" setup.iss
if($LASTEXITCODE){throw 'Installer failed'}
$name="HexVault-1.0.22-Setup.exe"
"$((Get-FileHash "out\$name").Hash.ToLowerInvariant())  $name" | Set-Content out\SHA256SUMS.txt -Encoding ascii
Get-Content out\SHA256SUMS.txt


if($env:RENDER_GUIDE -eq 'yes'){
 & "$framework\csc.exe" /nologo /target:exe /define:DEMO /main:HexVault.Demo /platform:x64 /codepage:65001 /out:out\demoUI.exe /win32icon:assets\HexVault.ico @refs @source Preview.cs
 if($LASTEXITCODE){throw 'Preview compile failed'}
 & .\out\demoUI.exe
 if($LASTEXITCODE){throw 'Preview failed'}
 $n=@(Get-ChildItem out/demo-cache/Artwork -Filter '*.jpg').Count
 Write-Host "Gallery images ready: $n"
 if($n -lt 28){throw 'Gallery images unavailable'}
}
