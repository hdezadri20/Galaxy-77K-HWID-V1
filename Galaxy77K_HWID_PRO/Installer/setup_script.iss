[Setup]
AppName=GALAXY 77K HWID PRO
AppVersion=4.0
DefaultDirName={pf}\Galaxy77K\HWID Professional
DefaultGroupName=GALAXY 77K
OutputBaseFilename=Galaxy77K_HWID_Professional_Setup

[Files]
Source: "..\Project\bin\Release\net8.0-windows\Galaxy77K_HWID_Professional.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\keys.txt"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\Guides\*"; DestDir: "{app}\Guides"; Flags: ignoreversion recursesubdirs

[Icons]
Name: "{group}\GALAXY 77K HWID PRO"; Filename: "{app}\Galaxy77K_HWID_Professional.exe"
Name: "{commondesktop}\GALAXY 77K HWID PRO"; Filename: "{app}\Galaxy77K_HWID_Professional.exe"
