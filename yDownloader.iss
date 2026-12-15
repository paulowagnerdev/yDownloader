[Setup]
AppName=yDownloader
AppVersion=1.0.0
DefaultDirName={autopf}\yDownloader
DefaultGroupName=yDownloader
OutputDir=installer
OutputBaseFilename=yDownloader-Setup
ArchitecturesInstallIn64BitMode=x64
Compression=lzma2
SolidCompression=yes

[Files]
Source: "publish\win-x64\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{autoprograms}\yDownloader"; Filename: "{app}\yDownloader.Desktop.exe"
Name: "{autodesktop}\yDownloader"; Filename: "{app}\yDownloader.Desktop.exe"