#ifndef MyAppVersion
  #define MyAppVersion "0.1.2"
#endif
#ifndef PublishDir
  #define PublishDir "..\artifacts\publish"
#endif

[Setup]
AppId={{A3F87C16-D4F4-4B5D-A05D-49AE50245921}
AppName=LouderMe
AppVerName=LouderMe v{#MyAppVersion}
AppVersion={#MyAppVersion}
AppPublisher=Michel's Lab
AppPublisherURL=https://github.com/michels-lab
AppSupportURL=https://github.com/michels-lab/LouderME-Releases/releases
AppUpdatesURL=https://github.com/michels-lab/LouderME-Releases/releases
AppContact=michelslab.dev@gmail.com
VersionInfoCompany=Michel's Lab
VersionInfoDescription=LouderMe Desktop — Sound That Lifts You
VersionInfoProductName=LouderMe Desktop
DefaultDirName={autopf}\LouderMe
DefaultGroupName=LouderMe
DisableProgramGroupPage=yes
OutputDir=..\artifacts
OutputBaseFilename=LouderMe-Setup-v{#MyAppVersion}
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
DisableWelcomePage=no
LicenseFile=..\..\LICENSE
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
PrivilegesRequired=admin
PrivilegesRequiredOverridesAllowed=dialog
SetupIconFile=..\src\LouderMeDesktop\Assets\LouderMe.ico
UninstallDisplayIcon={app}\LouderMe.exe
SetupLogging=yes
CloseApplications=yes
RestartApplications=no

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"
Name: "spanish"; MessagesFile: "compiler:Languages\Spanish.isl"

[CustomMessages]
english.DesktopShortcut=Create a desktop shortcut
spanish.DesktopShortcut=Crear un acceso directo en el escritorio
english.StartupOption=Register this copy for Windows sign-in (if no entry exists)
spanish.StartupOption=Registrar esta copia al iniciar Windows (si no existe una entrada)
english.AdditionalOptions=Additional options:
spanish.AdditionalOptions=Opciones adicionales:
english.LaunchApp=Launch LouderMe
spanish.LaunchApp=Abrir LouderMe
english.PinTaskbarHelp=Show how to pin LouderMe to the taskbar
spanish.PinTaskbarHelp=Ver cómo anclar LouderMe a la barra de tareas

[Files]
Source: "TaskbarPinning.txt"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#PublishDir}\LouderMe.exe"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{autoprograms}\LouderMe"; Filename: "{app}\LouderMe.exe"; IconFilename: "{app}\LouderMe.exe"
Name: "{autodesktop}\LouderMe"; Filename: "{app}\LouderMe.exe"; IconFilename: "{app}\LouderMe.exe"; Tasks: desktopicon

[InstallDelete]
; Remove only our obsolete Start Menu shortcut on upgrade; preserve all data.
Type: files; Name: "{autoprograms}\LouderMe Developer Edition.lnk"

[Tasks]
Name: "desktopicon"; Description: "{cm:DesktopShortcut}"; GroupDescription: "{cm:AdditionalOptions}"; Flags: unchecked
; This task alone is never replayed from a prior installation.
Name: "startup"; Description: "{cm:StartupOption}"; GroupDescription: "{cm:AdditionalOptions}"; Flags: unchecked checkedonce

[Registry]
Root: HKCU; Subkey: "Software\Microsoft\Windows\CurrentVersion\Run"; ValueType: string; ValueName: "LouderMe"; ValueData: """{app}\LouderMe.exe"" --startup"; Tasks: startup; Flags: createvalueifdoesntexist; Check: StartupRegistrationAvailable

[Run]
Filename: "{app}\LouderMe.exe"; Description: "{cm:LaunchApp}"; Flags: nowait postinstall skipifsilent
Filename: "{sys}\notepad.exe"; Parameters: """{app}\TaskbarPinning.txt"""; Description: "{cm:PinTaskbarHelp}"; Flags: nowait postinstall skipifsilent unchecked

[Code]
const
  StartupRunKey = 'Software\Microsoft\Windows\CurrentVersion\Run';
  StartupValueName = 'LouderMe';

function InstalledStartupCommand: String;
begin
  Result := '"' + ExpandConstant('{app}\LouderMe.exe') + '" --startup';
end;

function StartupRegistrationAvailable: Boolean;
begin
  { Leave every preexisting entry untouched, including another copy or unknown type.
    The normal app provides explicit transfer after reading the current state. }
  Result := not RegValueExists(HKCU, StartupRunKey, StartupValueName);
  if not Result then Log('Existing LouderMe startup registration preserved.');
end;

procedure CurUninstallStepChanged(CurUninstallStep: TUninstallStep);
var
  Existing: String;
begin
  if CurUninstallStep = usUninstall then begin
    { Only remove the command for the copy actually being uninstalled. }
    if RegQueryStringValue(HKCU, StartupRunKey, StartupValueName, Existing) then begin
      if CompareText(Existing, InstalledStartupCommand) = 0 then begin
        if not RegDeleteValue(HKCU, StartupRunKey, StartupValueName) then
          Log('LouderMe startup registration cleanup could not be verified.');
      end else Log('Different LouderMe startup registration preserved.');
    end;
  end;
end;
