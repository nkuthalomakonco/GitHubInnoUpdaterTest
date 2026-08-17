#define AppName "GitHubInnoUpdaterTest"
#define AppPublisher "Test Publisher"
#define AppExeName "GitHubInnoUpdaterTest.exe"
#define AppVersion GetEnv("APP_VERSION")

[Setup]
AppId={{D7F72F32-5A4E-4D8A-9F13-6B6A91A4A5C2}
AppName={#AppName}
AppVersion={#AppVersion}
AppVerName={#AppName} {#AppVersion}
AppPublisher={#AppPublisher}

DefaultDirName={localappdata}\{#AppName}
DefaultGroupName={#AppName}

PrivilegesRequired=lowest
ArchitecturesAllowed=x64
ArchitecturesInstallIn64BitMode=x64

OutputDir=installer-output
OutputBaseFilename=GitHubInnoUpdaterTest-Setup

Compression=lzma
SolidCompression=yes

WizardStyle=modern
UninstallDisplayName={#AppName}

CloseApplications=yes
RestartApplications=yes

SetupIconFile=green_icon.ico
UninstallDisplayIcon={app}\GitHubInnoUpdaterTest.exe

[Files]
Source: "publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\{#AppName}"; Filename: "{app}\{#AppExeName}"
Name: "{autodesktop}\{#AppName}"; Filename: "{app}\{#AppExeName}"

[Run]
Filename: "{app}\{#AppExeName}"; Description: "Launch {#AppName}"; Flags: nowait postinstall skipifsilent
