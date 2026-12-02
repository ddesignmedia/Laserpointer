@echo off
setlocal
set CSC=C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe

if not exist "%CSC%" (
    echo Fehler: Microsoft .NET Compiler nicht gefunden unter %CSC%
    pause
    exit /b 1
)

echo Kompiliere LaserPointer.cs zu LaserPointer.exe ...
"%CSC%" /nologo /target:winexe /optimize+ /win32icon:"%~dp0LaserPointer.ico" /out:"%~dp0LaserPointer.exe" /reference:System.Windows.Forms.dll /reference:System.Drawing.dll "%~dp0LaserPointer.cs"

if %ERRORLEVEL% equ 0 (
    echo Fertig! LaserPointer.exe wurde erfolgreich erstellt.
) else (
    echo Fehler beim Kompilieren.
)
endlocal
