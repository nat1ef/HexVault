[Setup]
AppId=RiftShelfClassic4
AppName=RiftShelf Classic
AppVersion=4.0.0
AppPublisher=nat1ef
DefaultDirName={localappdata}\Programs\RiftShelfClassic
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
OutputDir=out
OutputBaseFilename=RiftShelf-Classic-4.0.0-Setup
SetupIconFile=assets\RiftShelf.ico
UninstallDisplayIcon={app}\RiftShelf.ico
WizardStyle=modern
RestartApplications=no
[Tasks]
Name: "alerts"; Description: "Use Classic for hourly decay reminders"; Flags: unchecked
Name: "desktop"; Description: "Create a RiftShelf Classic desktop shortcut"
[Files]
Source: "Prepare.exe"; Flags: dontcopy
Source: "changes.json"; Flags: dontcopy
Source: "runtime.json"; Flags: dontcopy
Source: "{tmp}\stage\*"; DestDir: "{app}"; Flags: external recursesubdirs ignoreversion; ExternalSize: 300000000
Source: "assets\RiftShelf.ico"; DestDir: "{app}"; Flags: ignoreversion
Source: "Reminders.ps1"; DestDir: "{app}"; Flags: ignoreversion
[Icons]
Name: "{userprograms}\RiftShelf Classic"; Filename: "{app}\RiftShelf.exe"; IconFilename: "{app}\RiftShelf.ico"; AppUserModelID: "RiftShelf.Desktop"
Name: "{userdesktop}\RiftShelf Classic"; Filename: "{app}\RiftShelf.exe"; IconFilename: "{app}\RiftShelf.ico"; Tasks: desktop
[Run]
Filename: "{app}\RiftShelf.exe"; Description: "Launch RiftShelf Classic"; Flags: nowait postinstall skipifsilent
[Code]
var Base: TInputDirWizardPage;
procedure InitializeWizard;
begin
 Base:=CreateInputDirPage(wpWelcome,'Locate LoLHub 1.0.1','A compatible local installation is required.','Select the folder containing LoLHub.exe. Close LoLHub and RiftShelf first. The originals will be left in place. On first launch Classic imports matching profiles into a separate local folder.',False,'');
 Base.Add('LoLHub folder');
 Base.Values[0]:=ExpandConstant('{localappdata}\Programs\LoLHub');
end;
function PrepareToInstall(var NeedsRestart: Boolean): String;
var rc: Integer;
begin
 Result:='Could not verify LoLHub 1.0.1. Check the original installation and the selected folder.';
 if not FileExists(AddBackslash(Base.Values[0])+'LoLHub.exe') then exit;
 if Pos('"',Base.Values[0])>0 then exit;
 if CompareText(RemoveBackslashUnlessRoot(Base.Values[0]),RemoveBackslashUnlessRoot(WizardDirValue))=0 then exit;
 ExtractTemporaryFile('Prepare.exe');
 ExtractTemporaryFile('changes.json');
 ExtractTemporaryFile('runtime.json');
 if Exec(ExpandConstant('{tmp}\Prepare.exe'), '"'+RemoveBackslashUnlessRoot(Base.Values[0])+'" "'+ExpandConstant('{tmp}\stage')+'"',ExpandConstant('{tmp}'),SW_HIDE,ewWaitUntilTerminated,rc) and (rc=0) then Result:='';
end;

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


