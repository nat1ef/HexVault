[Setup]
AppId=RiftShelfDesktop
AppName=RiftShelf
AppVersion=1.0.1
VersionInfoVersion=1.0.1.0
AppPublisher=nat1ef
DefaultDirName={localappdata}\Programs\RiftShelf
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
OutputDir=out
OutputBaseFilename=RiftShelf-1.0.1-Setup
SetupIconFile=assets\RiftShelf.ico
UninstallDisplayIcon={app}\RiftShelf.exe
WizardStyle=modern
RestartApplications=no
[Tasks]
Name: "alerts"; Description: "Check saved decay estimates hourly while signed in"
Name: "desktop"; Description: "Create desktop shortcut"
[Files]
Source: "out\ranks\*.png"; DestDir: "{app}\ranks"; Flags: ignoreversion
Source: "out\RiftShelf.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "Reminders.ps1"; DestDir: "{app}"; Flags: ignoreversion
[Icons]
Name: "{userprograms}\RiftShelf"; Filename: "{app}\RiftShelf.exe"; AppUserModelID: "RiftShelf.Desktop"
Name: "{userdesktop}\RiftShelf"; Filename: "{app}\RiftShelf.exe"; Tasks: desktop
[Run]
Filename: "{app}\RiftShelf.exe"; Description: "Launch RiftShelf"; Flags: nowait postinstall skipifsilent
[Code]
procedure Reminders(mode: String);
var rc: Integer;
begin
 if not Exec(ExpandConstant('{sys}\WindowsPowerShell\v1.0\powershell.exe'), '-NoProfile -NonInteractive -File "'+ExpandConstant('{app}\Reminders.ps1')+'" '+mode,ExpandConstant('{app}'),SW_HIDE,ewWaitUntilTerminated,rc) or (rc<>0) then
 SuppressibleMsgBox('Could not update hourly reminders. Check Windows Task Scheduler.',mbInformation,MB_OK,IDOK);
end;
procedure CurStepChanged(step: TSetupStep);
begin
 if step=ssPostInstall then begin
 if WizardIsTaskSelected('alerts') then Reminders('install') else Reminders('remove');
 end;
end;
procedure CurUninstallStepChanged(step: TUninstallStep);
begin
 if step=usUninstall then Reminders('remove');
end;
