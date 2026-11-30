; Inno Setup Script for RDP Shadow (Stable Installer Edition)
; Generated for x64 / AMD64 Windows Architecture

#define MyAppName "RDP Shadow"
#define MyAppVersion "1.0.0"
#define MyAppPublisher "RDP Shadow"
#define MyAppExeName "RDPShadow.exe"

[Setup]
AppId={{D37F8E92-23A4-4B29-87D1-016E8C18972E}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppVerName={#MyAppName}
UninstallDisplayName={#MyAppName}
AppPublisher={#MyAppPublisher}
DefaultDirName={localappdata}\Programs\RDP Shadow
DefaultGroupName={#MyAppName}
AllowNoIcons=yes
LicenseFile=d:\RDP_Shadow\TERMS_AND_CONDITIONS.txt
OutputDir=d:\RDP_Shadow\Windows\Releases\Stable
OutputBaseFilename=RDP_Shadow_v1.0.0_Setup_x64_AMD
SetupIconFile=d:\RDP_Shadow\Windows\app.ico
Compression=lzma2/ultra64
SolidCompression=yes
WizardStyle=modern
ArchitecturesInstallIn64BitMode=x64compatible
PrivilegesRequired=lowest
CloseApplications=yes
CloseApplicationsFilter=RDPShadow.exe,RDP_Shadow*.exe
UninstallDisplayIcon={app}\{#MyAppExeName}
VersionInfoVersion=1.0.0.0
VersionInfoCompany=RDP Shadow
VersionInfoDescription=RDP Shadow Setup Wizard (x64 / AMD64)
VersionInfoProductName=RDP Shadow
VersionInfoProductVersion=1.0.0.0

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Files]
Source: "d:\RDP_Shadow\Windows\bin\Release\{#MyAppExeName}"; DestDir: "{app}"; Flags: ignoreversion
Source: "d:\RDP_Shadow\Windows\bin\Release\AxMSTSCLib.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "d:\RDP_Shadow\Windows\bin\Release\MSTSCLib.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "d:\RDP_Shadow\Windows\bin\Release\app.ico"; DestDir: "{app}"; Flags: ignoreversion
Source: "d:\RDP_Shadow\Windows\bin\Release\{#MyAppExeName}.config"; DestDir: "{app}"; Flags: ignoreversion
Source: "d:\RDP_Shadow\LICENSE"; DestDir: "{app}"; Flags: ignoreversion
Source: "d:\RDP_Shadow\TERMS_AND_CONDITIONS.txt"; DestDir: "{app}"; Flags: ignoreversion

[UninstallDelete]
Type: filesandordirs; Name: "{app}"

[Icons]
Name: "{code:GetProgramsFolder}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; IconFilename: "{app}\app.ico"
Name: "{code:GetDesktopFolder}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; IconFilename: "{app}\app.ico"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "{cm:LaunchProgram,{#StringChange(MyAppName, '&', '&&')}}"; Flags: nowait postinstall skipifsilent

[Code]
var
  InstallScopePage: TInputOptionWizardPage;

procedure InitializeWizard;
begin
  // Create an integrated wizard page right after the Terms and Conditions (wpLicense) page
  InstallScopePage := CreateInputOptionPage(
    wpLicense,
    'Installation Scope',
    'Choose who this application should be installed for',
    'Please select whether you want to install RDP Shadow only for yourself or for all users on this computer:',
    True, False);

  // Option 0: Current User (Default)
  InstallScopePage.Add('Install for me only (Current user: ' + ExpandConstant('{username}') + ')');
  // Option 1: All Users
  InstallScopePage.Add('Install for all users of this computer');

  // Set default selection to Current User (Index 0)
  InstallScopePage.SelectedValueIndex := 0;
end;

function NextButtonClick(CurPageID: Integer): Boolean;
begin
  Result := True;
  if (InstallScopePage <> nil) and (CurPageID = InstallScopePage.ID) then
  begin
    if InstallScopePage.SelectedValueIndex = 1 then
    begin
      // All Users target
      WizardForm.DirEdit.Text := ExpandConstant('{commonpf}\RDP Shadow');
    end
    else
    begin
      // Current User target
      WizardForm.DirEdit.Text := ExpandConstant('{localappdata}\Programs\RDP Shadow');
    end;
  end;
end;

function GetProgramsFolder(Param: String): String;
begin
  if (InstallScopePage <> nil) and (InstallScopePage.SelectedValueIndex = 1) then
    Result := ExpandConstant('{commonprograms}')
  else
    Result := ExpandConstant('{userprograms}');
end;

function GetDesktopFolder(Param: String): String;
begin
  if (InstallScopePage <> nil) and (InstallScopePage.SelectedValueIndex = 1) then
    Result := ExpandConstant('{commondesktop}')
  else
    Result := ExpandConstant('{userdesktop}');
end;

function InitializeUninstall(): Boolean;
var
  ErrorCode: Integer;
begin
  Result := True;
  // Cleanly terminate any running RDP Shadow process so no binaries are locked in RAM (System32 absolute path)
  Exec(ExpandConstant('{sys}\taskkill.exe'), '/F /IM RDPShadow.exe /T', '', SW_HIDE, ewWaitUntilTerminated, ErrorCode);
  Exec(ExpandConstant('{sys}\taskkill.exe'), '/F /IM RDP_Shadow*.exe /T', '', SW_HIDE, ewWaitUntilTerminated, ErrorCode);
end;

procedure CurUninstallStepChanged(CurUninstallStep: TUninstallStep);
var
  AppDataDir: String;
  FindRec: TFindRec;
begin
  if CurUninstallStep = usPostUninstall then
  begin
    // Clean up any temporary files/caches in %APPDATA%\RDPShadow EXCEPT saved_connections.json and .bak
    AppDataDir := ExpandConstant('{userappdata}\RDPShadow');
    if DirExists(AppDataDir) then
    begin
      if FindFirst(AppDataDir + '\*', FindRec) then
      begin
        try
          repeat
            if (FindRec.Name <> '.') and (FindRec.Name <> '..') and
               (CompareText(FindRec.Name, 'saved_connections.json') <> 0) and
               (CompareText(FindRec.Name, 'saved_connections.json.bak') <> 0) then
            begin
              if (FindRec.Attributes and FILE_ATTRIBUTE_DIRECTORY) <> 0 then
                DelTree(AppDataDir + '\' + FindRec.Name, True, True, True)
              else
                DeleteFile(AppDataDir + '\' + FindRec.Name);
            end;
          until not FindNext(FindRec);
        finally
          FindClose(FindRec);
        end;
      end;
    end;
  end;
end;
