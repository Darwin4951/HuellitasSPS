# Huellitas SPS — Adopción de Mascotas

Proyecto de clase 3 de **Programación para Dispositivos Móviles I** (UCENM, sección SPS – 141399).

Catálogo de adopción del refugio Huellitas SPS: cada mascota tiene foto, un video corto
y una ficha que la app lee en voz alta.

- **API REST** en C# / .NET 10 con arquitectura limpia, Entity Framework Core y SQL Server.
- **App Android** en Java que consume la API con Retrofit + OkHttp.

## Contenido del repositorio

```
HuellitasSPS/
├── API/            ← API REST (solución de Visual Studio: API/HuellitasSPS.slnx)
├── Android/        ← App Android (abrir esta carpeta en Android Studio)
├── BaseDatos/      ← Scripts SQL de SQL Server
│   ├── 01-CrearEstructura.sql   Base, tablas Especies y Mascotas, y especies semilla
│   └── 02-DatosEjemplo.sql      Mascotas de ejemplo
├── APK/            ← HuellitasSPS-debug.apk, listo para instalar
└── Documentacion/  ← Informe técnico, presentación, diagramas y capturas
```

## Arquitectura

```
App Android (Retrofit/OkHttp)
        │  HTTP / JSON / multipart
        ▼
API REST  ──  Api → Application → Domain
                       ▲
                 Infrastructure ──► SQL Server (datos)
                                └─► wwwroot/uploads (fotos y videos)
```

## Cómo ejecutar el proyecto

### Requisitos

- Visual Studio 2026 con **Desarrollo de ASP.NET y web** y el SDK de **.NET 10**
- **SQL Server Express** (instancia `.\SQLEXPRESS`)
- **Android Studio** con un emulador de API 26 o superior

### 1. Base de datos

Elige **una** de estas dos opciones:

- **Opción A (recomendada):** ejecuta `API/1-ConfigurarBD.bat`. Guarda la cadena de conexión
  en User Secrets y crea la base `HuellitasSPS` con la migración de EF Core.
- **Opción B:** en SQL Server Management Studio ejecuta `BaseDatos/01-CrearEstructura.sql`.
  Después guarda la conexión en User Secrets con el comando que aparece en `API/README.md`.

Para cargar las mascotas de ejemplo ejecuta, además, `BaseDatos/02-DatosEjemplo.sql`.

> Como pide el documento del proyecto, la cadena de conexión **no está en `appsettings.json`
> ni en este repositorio**: se guarda en User Secrets.

### 2. API

Abre `API/HuellitasSPS.slnx` en Visual Studio, elige `Adopciones.Api` como proyecto de inicio,
selecciona el perfil `http` y pulsa **F5**. También puedes ejecutar `API/2-IniciarAPI.bat`.

- Documentación interactiva (Scalar): http://localhost:5000/scalar/v1
- Detalle de endpoints, códigos HTTP y reglas: [API/README.md](API/README.md)

### 3. App Android

1. En Android Studio abre la carpeta `Android/` y espera a que Gradle sincronice.
2. Inicia un emulador y pulsa **Run**.

La URL de la API está en `Android/app/build.gradle` (`BASE_URL = http://10.0.2.2:5000/api/`).
`10.0.2.2` es la dirección con la que el emulador llega al equipo donde corre la API.
Para un teléfono físico, cambia esa dirección por la IP de tu PC en la red local.

Otra opción es instalar directamente `APK/HuellitasSPS-debug.apk`.

## Funcionalidades

- CRUD de mascotas, con búsqueda y filtros por especie, tamaño y estado
- Regla de negocio: una mascota **Adoptada** no puede volver a Disponible ni a Reservada
- Foto (JPG/PNG/WebP, 5 MB máx.) desde la galería o la cámara
- Video (MP4, 30 MB máx.) con reproducción por streaming
- Lectura de la ficha en voz alta (TextToSpeech en español)
- Errores claros: 400, 404, 413 y 415
