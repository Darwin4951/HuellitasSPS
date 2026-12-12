@echo off
REM Inicia la API en http://localhost:5000 (documentacion en /scalar/v1).
setlocal
cd /d "%~dp0"
dotnet run --project src\Adopciones.Api --launch-profile http
