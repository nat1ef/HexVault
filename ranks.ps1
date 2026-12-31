$expected=@{
iron='C453391CD7C8B5B5DB4B0D753BF81D6168BCB3C81246961ADD83B7E7F01C4230'
bronze='253003087E8C10CB6FFFD5C33CC06D31D7B45917BB0CA634E8C951DEB39C36F3'
silver='E71DC2B8CCF5673F4A65B9DB95657BBF9E2B880B24112A6FAC71B6492F1D99DE'
gold='23A35BC7D693DE49E049749C2F0D0921F2C8E7C65181D615E58A2AB6E3A47B77'
platinum='75AF4A0C4E16D343761098A0B706AA086B7083B84AF93401CA1E3F1C1A556340'
emerald='69D218BDC84C51C1EADA2EDD399B8B245DF0C0D80C19F54F6C9E72DFE9AFCD1C'
diamond='059CDE015EC14F97036C35D10CC070B8F6F6EBCCF9C4FCF4EA4AB902343E9AB1'
master='22118C65F4D0EE3E2776067BA57E295A566010705E8B80B6E2BA3E5191B8D287'
grandmaster='CB016209C335961CC56469A97C0A3CDC9C7203D13546E766E87F76523F9196C0'
challenger='6ABB3D74F4ED522AD361A32A60946533C5FB09F5DF82C26863D5209DA476293E'
}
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
 if((Get-FileHash $file).Hash -ne $expected[$tier]){throw "Emblem changed: $tier"}
 Write-Host "EMBLEM $tier $((Get-FileHash $file).Hash)"
}
