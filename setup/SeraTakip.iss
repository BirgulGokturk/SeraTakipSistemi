; Sera Takip Sistemi – Inno Setup kurulum betiği
; Derlemek için: setup\derle.ps1 (önce uygulamayı yayınlar, sonra bu betiği ISCC ile derler)

#define UygulamaAdi "Sera Takip Sistemi"
#define Surum "1.0.0"
#define Yayinci "Birgül GÖKTÜRK"
#define ExeAdi "SeraTakip.exe"
#define RepoAdresi "https://github.com/BirgulGokturk/SeraTakipSistemi"

[Setup]
AppId={{F37F79B9-F920-4F81-9BDC-D27B79A7AA4D}
AppName={#UygulamaAdi}
AppVersion={#Surum}
AppVerName={#UygulamaAdi} {#Surum}
AppPublisher={#Yayinci}
AppPublisherURL={#RepoAdresi}
AppSupportURL={#RepoAdresi}/issues
AppUpdatesURL={#RepoAdresi}/releases
VersionInfoVersion={#Surum}
VersionInfoDescription={#UygulamaAdi} Kurulumu
; Yönetici izni istemeden, yalnızca bu kullanıcı için kurulur (%LOCALAPPDATA%\Programs).
PrivilegesRequired=lowest
DefaultDirName={autopf}\SeraTakip
DefaultGroupName={#UygulamaAdi}
DisableProgramGroupPage=yes
DisableWelcomePage=no
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
MinVersion=10.0
LicenseFile=lisans.txt
InfoBeforeFile=bilgi.txt
OutputDir=cikti
OutputBaseFilename=SeraTakip-Kurulum-{#Surum}
SetupIconFile=..\src\SeraTakip.UI\seratakip.ico
UninstallDisplayIcon={app}\{#ExeAdi}
UninstallDisplayName={#UygulamaAdi}
WizardStyle=modern
WizardImageFile=sihirbaz.bmp,sihirbaz@2x.bmp
WizardSmallImageFile=sihirbaz-kucuk.bmp,sihirbaz-kucuk@2x.bmp
Compression=lzma2/ultra64
SolidCompression=yes
CloseApplications=yes

[Languages]
Name: "turkish"; MessagesFile: "compiler:Languages\Turkish.isl"

[Tasks]
Name: "masaustu"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Files]
; dotnet publish çıktısı (kendi içinde .NET çalışma zamanını barındırır; hedef bilgisayara .NET kurmak gerekmez)
Source: "yayin\*"; DestDir: "{app}"; Excludes: "*.pdb"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{autoprograms}\{#UygulamaAdi}"; Filename: "{app}\{#ExeAdi}"
Name: "{autoprograms}\{#UygulamaAdi} kaldır"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#UygulamaAdi}"; Filename: "{app}\{#ExeAdi}"; Tasks: masaustu

[Run]
Filename: "{app}\{#ExeAdi}"; Description: "{cm:LaunchProgram,{#UygulamaAdi}}"; Flags: nowait postinstall skipifsilent

; Not: Veritabanı (%LOCALAPPDATA%\SeraTakip\seratakip.db) kullanıcı verisi olduğu için kaldırma sırasında silinmez.
