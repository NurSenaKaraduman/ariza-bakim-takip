#ifndef PublishDir
  #define PublishDir "..\artifacts\publish\win-x64"
#endif
#ifndef SetupOutput
  #define SetupOutput "..\artifacts\setup"
#endif
[Setup]
AppId={{69340C15-9AA5-43C0-B9BE-84A6935D57FC}
AppName=Arıza Analizi ve Bakım Takip Sistemi
AppVersion=1.0.0
AppPublisher=Nursena Karaduman
DefaultDirName={localappdata}\Programs\ArizaBakimTakip
DefaultGroupName=Arıza ve Bakım Takip
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
OutputDir={#SetupOutput}
OutputBaseFilename=ArizaBakimTakip_Setup
Compression=lzma2/fast
SolidCompression=yes
WizardStyle=modern
UninstallDisplayIcon={app}\ArizaBakimTakip.WinForms.exe
CloseApplications=yes
[Languages]
Name: "turkish"; MessagesFile: "compiler:Languages\Turkish.isl"
[Tasks]
Name: "desktopicon"; Description: "Masaüstü kısayolu oluştur"; Flags: unchecked
[Files]
Source: "{#PublishDir}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs
[Icons]
Name: "{group}\Arıza ve Bakım Takip"; Filename: "{app}\ArizaBakimTakip.WinForms.exe"
Name: "{autodesktop}\Arıza ve Bakım Takip"; Filename: "{app}\ArizaBakimTakip.WinForms.exe"; Tasks: desktopicon
[Run]
Filename: "{app}\ArizaBakimTakip.WinForms.exe"; Description: "Uygulamayı başlat"; Flags: nowait postinstall skipifsilent
; Kullanıcı veritabanı {localappdata}\ArizaBakimTakip içinde kalır; kaldırıcı onu silmez.
