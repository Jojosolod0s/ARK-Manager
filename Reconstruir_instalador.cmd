@echo off
setlocal
cd /d "%~dp0"
set "FX=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319"
if not exist "%FX%\csc.exe" goto fail
if not exist "ARKManager.exe" goto fail
if not exist "Instalador\Setup.cs" goto fail
set "FLAGS=/nologo /target:winexe /platform:x64 /optimize+ /win32icon:Codigo\ARKManager.ico /r:System.dll /r:System.Core.dll /r:Microsoft.CSharp.dll /r:System.Xml.dll /r:System.Xaml.dll /r:%FX%\WPF\PresentationCore.dll /r:%FX%\WPF\PresentationFramework.dll /r:%FX%\WPF\WindowsBase.dll"
"%FX%\csc.exe" %FLAGS% /define:REMOVE /out:Instalador\Desinstalar.exe Instalador\Setup.cs
if errorlevel 1 goto fail
"%FX%\csc.exe" %FLAGS% /resource:ARKManager.exe,ARKManager.exe /resource:Instalador\Desinstalar.exe,Desinstalar.exe /out:ARKManager_Setup_6.0.3.exe Instalador\Setup.cs
if errorlevel 1 goto fail
echo Listo. ARKManager_Setup_6.0.3.exe
pause
exit /b 0
:fail
echo Revisa el ejecutable, el codigo y .NET Framework 4.8 x64.
pause
exit /b 1
