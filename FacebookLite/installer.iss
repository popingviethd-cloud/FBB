#define MyAppName "Facebook Lite"
#define MyAppVersion "1.0.0"
#define MyAppPublisher "Facebook Lite"
#define MyAppExeName "FacebookLite.exe"

[Setup]
AppId={{A9BC6B12-65F4-4AC8-8B7D-8B3D40D6A2B1}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
DefaultDirName={autopf}\Facebook Lite
DefaultGroupName=Facebook Lite
OutputDir=installer-output
OutputBaseFilename=FacebookLite-Setup-x64
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
ArchitecturesInstallIn64BitMode=x64
PrivilegesRequired=lowest
UninstallDisplayIcon={app}\{#MyAppExeName}

[Files]
Source: "publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\Facebook Lite"; Filename: "{app}\{#MyAppExeName}"
Name: "{autodesktop}\Facebook Lite"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Tasks]
Name: "desktopicon"; Description: "Tao bieu tuong ngoai Desktop"; GroupDescription: "Tuy chon bo sung:"

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "Mo Facebook Lite"; Flags: nowait postinstall skipifsilent
