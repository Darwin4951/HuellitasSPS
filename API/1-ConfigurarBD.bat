@echo off
REM Configura la conexion a SQL Server y crea la base de datos HuellitasSPS.
REM La cadena de conexion se guarda en User Secrets (fuera del proyecto y de GitHub),
REM como exige el documento del proyecto. Cambia CONN si usas otra instancia.
setlocal
cd /d "%~dp0"
set "CONN=Server=.\SQLEXPRESS;Database=HuellitasSPS;Trusted_Connection=True;TrustServerCertificate=True;"
dotnet tool restore
if errorlevel 1 goto :fallo
dotnet user-secrets set "ConnectionStrings:Default" "%CONN%" --project src\Adopciones.Api
if errorlevel 1 goto :fallo
dotnet ef database update --project src\Adopciones.Infrastructure --startup-project src\Adopciones.Api
if errorlevel 1 goto :fallo
echo Base de datos HuellitasSPS lista.
exit /b 0
:fallo
echo No se pudo configurar la base. Revisa que SQL Server Express este iniciado.
exit /b 1
