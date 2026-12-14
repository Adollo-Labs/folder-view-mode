@echo off
cd /d "%~dp0"
"%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /platform:x64 /win32icon:app.ico /out:FolderViewMode.exe FolderViewMode.cs Ui.cs
exit /b %errorlevel%
