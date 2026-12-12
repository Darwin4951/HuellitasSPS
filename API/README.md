# Huellitas SPS — API REST de adopción de mascotas

API REST hecha en **C# / .NET 10** con **arquitectura limpia** y **SQL Server**.
La consume la app Android de Huellitas SPS.

## Estructura del proyecto

```
API/
├── HuellitasSPS.slnx          ← Abrir esta solución en Visual Studio 2026
├── 1-ConfigurarBD.bat         ← Guarda la conexión en User Secrets y crea la base
├── 2-IniciarAPI.bat           ← Inicia la API sin Visual Studio
├── docs/
│   └── openapi.json           ← Contrato de la API
├── src/
│   ├── Adopciones.Domain/         Entidades y reglas de negocio (no depende de nada)
│   ├── Adopciones.Application/    Casos de uso, DTOs, validaciones e interfaces
│   ├── Adopciones.Infrastructure/ EF Core + SQL Server, repositorios y archivos
│   └── Adopciones.Api/            Controladores, Program.cs y configuración
└── tests/
    └── Adopciones.Application.Tests/  Pruebas xUnit
```

**Flujo de una solicitud:**
`Controlador (Api)` → `Servicio (Application)` → `Repositorio (Infrastructure)` → `SQL Server`.
Las reglas de negocio viven en la entidad `Mascota` (Domain).

## Requisitos

- Visual Studio 2026 con la carga de trabajo **Desarrollo de ASP.NET y web**
- SDK de **.NET 10**
- **SQL Server Express** (instancia `.\SQLEXPRESS`)

## 1. Configurar la conexión y crear la base de datos

Como pide el documento del proyecto, la cadena de conexión **no está en `appsettings.json`
ni en GitHub**: se guarda en **User Secrets**, un archivo fuera del proyecto
(`%APPDATA%\Microsoft\UserSecrets\HuellitasSPS.MascotasAPI\secrets.json`).

Ejecuta `1-ConfigurarBD.bat`. El script:

1. Restaura la herramienta `dotnet-ef`.
2. Guarda la conexión en User Secrets:
   `Server=.\SQLEXPRESS;Database=HuellitasSPS;Trusted_Connection=True;TrustServerCertificate=True;`
3. Aplica la migración `InitialCreate`: crea las tablas `Especies` y `Mascotas` y carga
   las especies `Perro`, `Gato` y `Otro` (datos semilla).

Si usas otra instancia de SQL Server, cambia la variable `CONN` del script.
Para hacerlo a mano:

```powershell
dotnet user-secrets set "ConnectionStrings:Default" "Server=.\SQLEXPRESS;Database=HuellitasSPS;Trusted_Connection=True;TrustServerCertificate=True;" --project src\Adopciones.Api
dotnet ef database update --project src\Adopciones.Infrastructure --startup-project src\Adopciones.Api
```

También se puede usar la variable de entorno `ConnectionStrings__Default`.
Los scripts de `../BaseDatos/` crean la misma estructura (y datos de ejemplo) desde SQL Server Management Studio.

## 2. Ejecutar la API

- **Visual Studio:** abre `HuellitasSPS.slnx`, elige `Adopciones.Api` como proyecto de inicio,
  selecciona el perfil `http` y pulsa **F5**.
- **Consola:** ejecuta `2-IniciarAPI.bat`.

| Recurso | URL |
|---|---|
| API | `http://localhost:5000` |
| Documentación interactiva (Scalar) | `http://localhost:5000/scalar/v1` |
| OpenAPI | `http://localhost:5000/openapi/v1.json` |
| Desde el emulador Android | `http://10.0.2.2:5000` |

Pruebas: `dotnet test HuellitasSPS.slnx`

## Endpoints

**Especies**

| Método | Ruta | Descripción |
|---|---|---|
| GET | `/api/especies` | Lista de especies |

**Mascotas**

| Método | Ruta | Descripción |
|---|---|---|
| GET | `/api/mascotas` | Catálogo paginado (filtros: `search`, `especieId`, `tamano`, `estado`, `page`, `pageSize`) |
| GET | `/api/mascotas/{id}` | Ficha de una mascota |
| POST | `/api/mascotas` | Registrar mascota → 201 |
| PUT | `/api/mascotas/{id}` | Actualizar ficha |
| DELETE | `/api/mascotas/{id}` | Eliminar mascota y sus archivos → 204 |
| PATCH | `/api/mascotas/{id}/estado` | Cambiar estado |
| PUT / GET / DELETE | `/api/mascotas/{id}/imagen` | Foto (multipart, campo `archivo`, JPG/PNG/WebP, 5 MB máx.) |
| PUT | `/api/mascotas/{id}/imagen-base64` | Foto JPEG en Base64 (JSON `{ "imagenBase64": "..." }`) |
| PUT / GET / DELETE | `/api/mascotas/{id}/video` | Video (multipart, campo `archivo`, MP4, 30 MB máx.) |

En `src/Adopciones.Api/Adopciones.Api.http` hay ejemplos listos para probar desde Visual Studio.

### Valores permitidos

- `sexo`: `Macho`, `Hembra`
- `tamano`: `Pequeño`, `Mediano`, `Grande`
- `estado`: `Disponible`, `Reservada`, `Adoptada`

Si no se envía `estado`, el listado muestra solo las mascotas **Disponibles**.

### Regla de negocio

Una mascota **Adoptada** no puede volver a **Disponible** ni a **Reservada**.
Si se intenta, la API responde **400 Bad Request** con un cuerpo `ProblemDetails`.

### Errores

Todos los errores tienen formato `ProblemDetails` (`status`, `title`, `detail`):
201 + `Location` (creado), 200 (consulta/actualización), 204 (eliminado),
400 (datos inválidos), 404 (no existe), 413 (archivo muy grande), 415 (formato no permitido)
y 500 (error interno).

## Alcance

Es un proyecto académico: no tiene autenticación y CORS está abierto para la app Android.
