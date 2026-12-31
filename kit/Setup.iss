[Setup]
AppId=RiftShelfClassic4
AppName=RiftShelf
AppVersion=1.0
AppPublisher=nat1ef
DefaultDirName={localappdata}\Programs\RiftShelfClassic
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
OutputDir=out
OutputBaseFilename=RiftShelf-1.0-Setup
SetupIconFile=RiftShelf.ico
UninstallDisplayIcon={app}\RiftShelf.ico
WizardStyle=modern
VersionInfoVersion=1.0.0.0
Compression=lzma2/fast
SolidCompression=yes
RestartApplications=no
[Tasks]
Name: "alerts"; Description: "Use RiftShelf for hourly decay reminders"; Flags: unchecked
Name: "desktop"; Description: "Create a RiftShelf desktop shortcut"
[Files]
Source: "bundle\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs
Source: "RiftShelf.ico"; DestDir: "{app}"; Flags: ignoreversion
Source: "Reminders.ps1"; DestDir: "{app}"; Flags: ignoreversion
[InstallDelete]
Type: files; Name: "{userprograms}\RiftShelf Classic.lnk"
Type: files; Name: "{userdesktop}\RiftShelf Classic.lnk"
[Icons]
Name: "{userprograms}\RiftShelf 1.0"; Filename: "{app}\RiftShelf.exe"; IconFilename: "{app}\RiftShelf.ico"; AppUserModelID: "RiftShelf.Desktop"
Name: "{userdesktop}\RiftShelf 1.0"; Filename: "{app}\RiftShelf.exe"; IconFilename: "{app}\RiftShelf.ico"; Tasks: desktop
[Run]
Filename: "{app}\RiftShelf.exe"; Description: "Launch RiftShelf 1.0"; Flags: nowait postinstall skipifsilent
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
 if WizardIsTaskSelected('alerts') then Reminders('install');
 end;
end;
procedure CurUninstallStepChanged(step: TUninstallStep);
begin
 if step=usUninstall then Reminders('remove');
end;


