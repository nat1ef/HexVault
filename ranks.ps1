$ErrorActionPreference='Stop'
[Net.ServicePointManager]::SecurityProtocol=[Net.SecurityProtocolType]::Tls12
$base='https://raw.communitydragon.org/latest/plugins/rcp-fe-lol-static-assets/global/default/images/ranked-emblem'
[void][IO.Directory]::CreateDirectory("$PSScriptRoot/out/ranks")
foreach($tier in 'iron','bronze','silver','gold','platinum','emerald','diamond','master','grandmaster','challenger'){
 $file="$PSScriptRoot/out/ranks/$tier.png"
 if(!(Test-Path $file)){
  & curl.exe -fsSL --retry 3 --max-time 25 -o "$file.tmp" "$base/emblem-$tier.png"
  if($LASTEXITCODE){throw "Missing emblem $tier"}
  Move-Item -LiteralPath "$file.tmp" -Destination $file
 }
 $bytes=[IO.File]::ReadAllBytes($file)
 if([BitConverter]::ToString($bytes,0,8) -ne '89-50-4E-47-0D-0A-1A-0A' -or $bytes.Length -gt 2MB){throw 'Invalid emblem'}
 Write-Host "EMBLEM $tier $((Get-FileHash $file).Hash)"
}