[Setup]
AppId=RiftShelfDesktop
AppName=HexVault
AppVersion=1.0.19
VersionInfoVersion=1.0.19.0
AppPublisher=nat1ef
DefaultDirName={localappdata}\Programs\HexVault
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
OutputDir=out
OutputBaseFilename=HexVault-1.0.19-Setup
SetupIconFile=assets\HexVault.ico
UninstallDisplayIcon={app}\HexVault.exe
WizardStyle=modern
RestartApplications=no
[Tasks]
Name: "alerts"; Description: "Check saved decay estimates hourly while signed in"
Name: "desktop"; Description: "Create desktop shortcut"
[Files]
Source: "out\ranks\*.png"; DestDir: "{app}\ranks"; Flags: ignoreversion
Source: "out\HexVault.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "Reminders.ps1"; DestDir: "{app}"; Flags: ignoreversion
[InstallDelete]
Type: files; Name: "{userprograms}\LaneVault.lnk"
Type: files; Name: "{userdesktop}\LaneVault.lnk"; Tasks: desktop
Type: files; Name: "{app}\RiftShelf.exe"
Type: files; Name: "{userprograms}\RiftShelf.lnk"
Type: files; Name: "{userdesktop}\RiftShelf.lnk"; Tasks: desktop
[Icons]
Name: "{userprograms}\HexVault"; Filename: "{app}\HexVault.exe"; AppUserModelID: "HexVault.Desktop"
Name: "{userdesktop}\HexVault"; Filename: "{app}\HexVault.exe"; Tasks: desktop
[Run]
Filename: "{app}\HexVault.exe"; Description: "Launch HexVault"; Flags: nowait postinstall skipifsilent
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
 if step=usUninstall then begin
   Reminders('remove');
   RegDeleteValue(HKCU, 'Software\Microsoft\Windows\CurrentVersion\Run', 'HexVault');
 end;
end;
