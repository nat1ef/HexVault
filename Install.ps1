param([string]$SourceDir = "$env:LOCALAPPDATA\Programs\LoLHub", [switch]$VerifyOnly)
$ErrorActionPreference='Stop'
$root = $PSScriptRoot
$baseHash='1a10da90d594dd6d806979afe86208b3d9e5eb54f0c42247846e9d88d93a72ea'
$patchedHash='119d5f94ba71631fc8c0b962976a12775dd905bf24e04e20be18384991c27a41'
$target = Join-Path $env:LOCALAPPDATA 'Programs\RiftShelf'
function Confirm-File($file,$hash){
 if((Get-FileHash -LiteralPath $file -Algorithm SHA256).Hash -ne $hash){throw "Unsupported or modified file: $file"}
}
function Build-Archive($source){
 Confirm-File $source $baseHash
 $bytes=[IO.File]::ReadAllBytes($source)
 $stream=New-Object IO.MemoryStream
 try{
  $steps=ConvertFrom-Json -InputObject ([IO.File]::ReadAllText((Join-Path $root 'changes.json')))
  foreach($op in $steps){
   if($op -is [string]){
    $b=[Text.Encoding]::UTF8.GetBytes($op)
    $stream.Write($b,0,$b.Length)
   }else{
    if($op.Count -ne 2){throw 'Invalid patch instruction'}
    $stream.Write($bytes,[int]$op[0],[int]$op[1])
   }
  }
  $out=$stream.ToArray()
  $sum=[BitConverter]::ToString([Security.Cryptography.SHA256]::Create().ComputeHash($out)).Replace('-','')
  if($sum -ne $patchedHash){throw 'Patched archive verification failed'}
  return ,$out
 }finally{$stream.Dispose()}
}
$source=Join-Path $SourceDir 'resources\app.asar'
if(!(Test-Path -LiteralPath $source)){throw 'Install the original LoLHub 1.0.1 first. See README.md.'}
$archive=Build-Archive $source
$manifest=ConvertFrom-Json -InputObject ([IO.File]::ReadAllText((Join-Path $root 'runtime.json')))
foreach($entry in $manifest.PSObject.Properties){
 if($entry.Name -notmatch '^(locales/)?[a-zA-Z0-9._-]+$'){throw 'Invalid runtime path'}
 Confirm-File (Join-Path $SourceDir $entry.Name) $entry.Value
}
Write-Host 'LoLHub 1.0.1 runtime and RiftShelf 1.2.2 archive verified.'
if($VerifyOnly){return}
if(Get-Process -Name LoLHub,LoLHubPlus,RiftShelf -ErrorAction SilentlyContinue){throw 'Exit both apps from the system tray and retry.'}
if(Test-Path -LiteralPath $target){throw 'RiftShelf already exists. This installer only supports a fresh installation.'}
$stage=$target+'.setup-'+[guid]::NewGuid().ToString('N')
[void][IO.Directory]::CreateDirectory((Join-Path $stage 'resources'))
[void][IO.Directory]::CreateDirectory((Join-Path $stage 'locales'))
foreach($entry in $manifest.PSObject.Properties){
 $name=$entry.Name
 if($name -eq 'LoLHub.exe'){$name='RiftShelf.exe'}
 $to=Join-Path $stage $name
 [IO.File]::Copy((Join-Path $SourceDir $entry.Name),$to,$false)
 Confirm-File $to $entry.Value
}
$asar=Join-Path $stage 'resources\app.asar'
[IO.File]::WriteAllBytes($asar,$archive)
Confirm-File $asar $patchedHash
$roaming=[Environment]::GetFolderPath('ApplicationData')
if((Test-Path (Join-Path $roaming 'lolhub-electron\accounts.json')) -and !(Test-Path (Join-Path $roaming 'RiftShelf'))){
 if((Read-Host 'Copy your existing LoLHub accounts, local key, backups and settings to RiftShelf? [y/N]') -eq 'y'){
  . (Join-Path $root 'Migrate.ps1')
  if((Copy-RiftShelfProfile $roaming) -ne 10){throw 'Profile migration incomplete'}
  Write-Host 'Profile copied and verified.'
 }
}
[IO.Directory]::Move($stage,$target)
$exe=Join-Path $target 'RiftShelf.exe'
$link=(New-Object -ComObject WScript.Shell).CreateShortcut((Join-Path ([Environment]::GetFolderPath('Programs')) 'RiftShelf.lnk'))
$link.TargetPath=$exe
$link.WorkingDirectory=$target
$link.Save()
Write-Host "Installed $exe"
if((Read-Host 'Enable hourly local decay checks while RiftShelf is closed? [y/N]') -eq 'y'){
 & (Join-Path $root 'Reminders.ps1') install
}
