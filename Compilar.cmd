@echo off
cd /d "%~dp0Codigo"
dotnet publish ARKManager.csproj -c Release -r win-x64 --self-contained true -o "..\Publicacion"
if errorlevel 1 pause
