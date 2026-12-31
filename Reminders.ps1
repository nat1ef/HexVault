$ErrorActionPreference='Stop'
$identity=[Security.Principal.WindowsIdentity]::GetCurrent()
$name='LoLHubPlus-Decay-'+$identity.User.Value
$restore=$args -contains 'remove'
if($restore){
 $task=Get-ScheduledTask -TaskName $name -ErrorAction SilentlyContinue
 if($task){Unregister-ScheduledTask -TaskName $name -Confirm:$false}
 Write-Host 'Background reminders removed.'
 return
}
$guard='$dir=Join-Path $env:USERPROFILE ''AppData\Local\Programs\RiftShelf''; if(Get-Process RiftShelf -ErrorAction SilentlyContinue){exit}; $file=Join-Path $dir ''resources\app.asar''; if((Test-Path -LiteralPath $file) -and (Get-FileHash -LiteralPath $file).Hash -eq ''119d5f94ba71631fc8c0b962976a12775dd905bf24e04e20be18384991c27a41''){Start-Process -FilePath (Join-Path $dir ''RiftShelf.exe'') -ArgumentList ''--decay-check'' -WindowStyle Hidden}'
$guard=$guard.Replace([char]13,' ').Replace([char]10,' ')
[void][scriptblock]::Create($guard)
$action=New-ScheduledTaskAction -Execute "$PSHOME\powershell.exe" -Argument ('-NoProfile -NonInteractive -WindowStyle Hidden -Command "'+$guard+'"')
$trigger=New-ScheduledTaskTrigger -Once -At (Get-Date).AddMinutes(5) -RepetitionInterval (New-TimeSpan -Hours 1)
$principal=New-ScheduledTaskPrincipal -UserId $identity.Name -LogonType Interactive -RunLevel Limited
$settings=New-ScheduledTaskSettingsSet -StartWhenAvailable -AllowStartIfOnBatteries -DontStopIfGoingOnBatteries -ExecutionTimeLimit (New-TimeSpan -Minutes 2)
Register-ScheduledTask -TaskName $name -Action $action -Trigger $trigger -Settings $settings -Principal $principal -Description 'RiftShelf hourly local decay reminders. Uses saved ranks only.' -Force | Out-Null
Write-Host 'Hourly reminders enabled.'
