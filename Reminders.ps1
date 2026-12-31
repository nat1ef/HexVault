param([ValidateSet("install","remove")]$Mode)
$ErrorActionPreference='Stop'
$identity=[Security.Principal.WindowsIdentity]::GetCurrent()
$name='HexVault-Decay-'+$identity.User.Value
$old='LoLHubPlus-Decay-'+$identity.User.Value
$exe=Join-Path $PSScriptRoot 'HexVault.exe'
if($Mode -eq 'install'){
 $action=New-ScheduledTaskAction -Execute $exe -Argument '--decay-check'
 $trigger=New-ScheduledTaskTrigger -Once -At (Get-Date).AddMinutes(5) -RepetitionInterval (New-TimeSpan -Hours 1)
 $principal=New-ScheduledTaskPrincipal -UserId $identity.Name -LogonType Interactive -RunLevel Limited
 Register-ScheduledTask -TaskName $name -Action $action -Trigger $trigger -Principal $principal -Force | Out-Null
}elseif(Get-ScheduledTask -TaskName $name -ErrorAction SilentlyContinue){
 Unregister-ScheduledTask -TaskName $name -Confirm:$false
}
$prior=Get-ScheduledTask -TaskName $old -ErrorAction SilentlyContinue
if($prior -and (($prior.Actions.Arguments -join ' ') -match 'RiftShelf')){
 Unregister-ScheduledTask -TaskName $old -Confirm:$false
}

$previous='RiftShelf-Decay-'+$identity.User.Value
$task=Get-ScheduledTask -TaskName $previous -ErrorAction SilentlyContinue
if($task -and $task.Actions.Execute -like '*\RiftShelf.exe' -and $task.Actions.Arguments -eq '--decay-check'){
 Unregister-ScheduledTask -TaskName $previous -Confirm:$false
}
