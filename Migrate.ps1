$ErrorActionPreference='Stop'
function Copy-RiftShelfProfile([string]$roaming) {
 $source=Join-Path $roaming 'lolhub-electron'
 $target=Join-Path $roaming 'RiftShelf'
 $stamp='RiftShelf-migration-v1.json'
 function Check-PathType([string]$item){
  if((Get-Item -LiteralPath $item -Force).Attributes -band [IO.FileAttributes]::ReparsePoint){throw 'Linked data path. Migration stopped.'}
 }
 function Validate-Profile([string]$dir){
  $file=Join-Path $dir 'accounts.json'
  $key=Join-Path $dir 'secret.key'
  if(!(Test-Path -LiteralPath $file -PathType Leaf)){throw 'Missing accounts file'}
  Check-PathType $file
  $raw=[IO.File]::ReadAllText($file)
  if(!$raw.TrimStart().StartsWith('[')){throw 'Invalid profile'}
  $items=ConvertFrom-Json -InputObject $raw; $count=if($null -eq $items){0}else{@($items).Count}
  if($count -gt 0 -or (Test-Path -LiteralPath $key)){
   Check-PathType $key
   if((Get-Item -LiteralPath $key).Length -ne 32){throw 'Invalid key file'}
  }
  return $count
 }
 if(Test-Path -LiteralPath $target){
  Check-PathType $target
  if(!(Test-Path -LiteralPath (Join-Path $target $stamp))){throw 'Existing unverified target. No files replaced.'}
  $null=Validate-Profile $target
  return 0
 }
 if(!(Test-Path -LiteralPath $source)){return 0}
 Check-PathType $source
 if(!(Test-Path -LiteralPath (Join-Path $source 'accounts.json'))){
  if(Test-Path -LiteralPath (Join-Path $source 'secret.key')){throw 'Missing accounts file'}
  return 0
 }
 $count=Validate-Profile $source
 $list=@('accounts.json','config.json','secret.key','Main_PersistedSettings.json','decay-reminders-v1.json')|Where-Object {Test-Path -LiteralPath (Join-Path $source $_) -PathType Leaf}
 $list=@($list)
 foreach($folder in @('LoLHubPlus-backups','RiftShelfPlus-backups')){
  $dir=Join-Path $source $folder
  if(Test-Path -LiteralPath $dir){
   Check-PathType $dir
   foreach($file in Get-ChildItem -LiteralPath $dir -File -Filter '*.json'){$list+=Join-Path $folder $file.Name}
  }
 }
 $stage=Join-Path $roaming ('RiftShelf-migrate-'+[guid]::NewGuid().ToString('N'))
 [void][IO.Directory]::CreateDirectory($stage)
 try{
  foreach($rel in $list){
   $from=Join-Path $source $rel
   $to=Join-Path $stage $rel
   Check-PathType $from
   [void][IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($to))
   [IO.File]::Copy($from,$to,$false)
  }
  if((Validate-Profile $stage) -ne $count){throw 'Profile count changed'}
  foreach($rel in $list){
   if((Get-FileHash -LiteralPath (Join-Path $source $rel) -Algorithm SHA256).Hash -ne (Get-FileHash -LiteralPath (Join-Path $stage $rel) -Algorithm SHA256).Hash){throw 'Copy verification failed'}
  }
  $receipt=@{accounts=$count;files=$list.Count;verified=$true;utc=[datetime]::UtcNow.ToString('o')}|ConvertTo-Json
  [IO.File]::WriteAllText((Join-Path $stage $stamp),$receipt)
  [IO.Directory]::Move($stage,$target)
  return 10
 }finally{
  if([IO.Directory]::Exists($stage) -and [IO.Path]::GetDirectoryName($stage) -eq $roaming -and [IO.Path]::GetFileName($stage) -match '^RiftShelf-migrate-[0-9a-f]{32}$'){
   Check-PathType $stage
   Remove-Item -LiteralPath $stage -Recurse -Force
  }
 }
}
