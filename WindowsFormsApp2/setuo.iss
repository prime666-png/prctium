[Setup]
AppName=Киносеть Экран
AppVersion=1.0
DefaultDirName={autopf}\Киносеть Экран
OutputBaseFilename=Setup
; Куда сохранить готовый Setup.exe (можно указать любую папку)
OutputDir=C:\Users\User\source\repos\WindowsFormsApp2\WindowsFormsApp2\bin\Debug

[Files]
; Исходный файл лежит в папке Debug
Source: "C:\Users\User\source\repos\WindowsFormsApp2\WindowsFormsApp2\bin\Debug\WindowsFormsApp2.exe"; DestDir: "{app}"

[Icons]
; Ярлык должен ссылаться на реальное имя exe-файла
Name: "{autodesktop}\Киносеть Экран"; Filename: "{app}\WindowsFormsApp2.exe"