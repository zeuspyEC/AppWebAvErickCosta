# AppWebAvErickCosta – PoliMusic

Aplicaciones Web Avanzadas · EPN – FIS · GR2SW · Erick Costa

Cinco versiones de la aplicación PoliMusic. Las cuatro primeras usan la base `BDD_PoliMusic` y la V5, la base propia del microservicio `BDD_PoliMusic_Song` (SQL Server):

| Carpeta | Laboratorio | Tecnología | Arquitectura |
|---|---|---|---|
| `webapppolimusicv1_asp` | Lab 02 | ASP clásico (VBScript + ADO, proveedor SQLOLEDB) | Páginas sueltas |
| `WebAppPoliMusicV2_ASPX_F2.0` | Lab 03 | ASP.NET Web Forms, .NET Framework 2.0 | Monolítica de una capa |
| `WebAppPoliMusicV3_ASPX_F4.8_NLAYER` | Lab 04 | ASP.NET Web Forms, .NET Framework 4.8 | N-Layer |
| `WebAppPoliMusicV4_ASPX_ASMX_F4.8` | Labs 07 y 08 | ASMX (SOAP + XML), ASP.NET Web API 2 (REST + XML) y Web Forms, .NET Framework 4.8 | Orientada a servicios |
| `MicroserviceSongV5` | Lab IIB-03 | ASP.NET Core 10, Minimal API, EF Core 10 | Microservicio |
| `MicroserviceSongControllerV5` | Lab IIB-03 | ASP.NET Core 10, controladores, EF Core 10 | Microservicio |

La solución `SlnAppPoliMusic.slnx` agrupa la V2, los cuatro proyectos de la V3, los tres de la V4 y los dos microservicios de la V5.

## V3 N-Layer

```
WebAppPoliMusicV3      (presentación: Web Forms + Site.Master)
   ├──> BLL.PoliMusicV3          (reglas de negocio)
   │        └──> DAL.PoliMusicV3 (SqlClient, consultas parametrizadas)
   └──> EntityLayer.PoliMusicV3  (User, Song, Constants, Hash)
```

La capa web referencia solo a BLL y EntityLayer; nunca a la DAL.

- Login, registro y cierre de sesión con autenticación por formularios.
- Página Canciones con GridView y barra de reproducción. Cada reproducción suma en `TBL_SONG.PLAYS` mediante `Play.ashx`.
- CRUD de canciones solo para el administrador.

## V4 Servicios web

```
WebAppPoliMusicV4 (Web Forms, puerto 51491)
   ├── SOAP + XML ──> WebServicePoliMusicV4    (ASMX, puerto 51490)      ──> BDD_PoliMusic
   └── REST + XML ──> WebApiPoliMusicRestXMLV4 (Web API 2, puerto 51492) ──> BDD_PoliMusic
```

La aplicación web no se conecta a la base de datos: solo consume los dos servicios.

| Servicio | Operaciones |
|---|---|
| `WebServiceSong.asmx` | `ReadDataSet`, `Read`, `Create`, `Update`, `Delete` |
| `/api/Song` | `GET`, `GET /{id}`, `POST` (201), `PUT /{id}` (204), `DELETE /{id}` (200) |

- La API responde en XML por defecto y en JSON si el cliente envía `Accept: application/json`. La documentación está en `/Help`.
- `Song.aspx` muestra una rejilla por consumo: REST, SOAP con objetos y SOAP con `DataSet`.

## V5 Microservicios (Minimal API y Controllers)

Dos microservicios equivalentes sobre la tabla `TBL_SONG` de `BDD_PoliMusic_Song` (script en `BaseDatos/`):

| Proyecto | Estilo | Swagger UI | Rutas |
|---|---|---|---|
| `MicroserviceSongV5` | Minimal API (`MapGroup`, `TypedResults`) | `http://localhost:5029/swagger` | `/api/songs` |
| `MicroserviceSongControllerV5` | `SongsController` con `[ApiController]` | `http://localhost:5065/swagger` | `/api/Songs` |

- Capas: `Models` (entidad `Song` y `SongRequest` validado), `Data` (`PoliMusicSongContext`), `Repositories` (`ISongRepository` registrado con `AddScoped`) y `Endpoints` o `Controllers`.
- Respuestas: `GET` 200/404, `POST` 201 con `Location` o 400, `PUT` 200/404/400, `DELETE` 204/404.
- OpenAPI en `/openapi/v1.json` y Swagger UI (Swashbuckle) sobre ese documento.
- Ejecución: `cd MicroserviceSongV5` (o `MicroserviceSongControllerV5`) y `dotnet run`. Requiere el SDK de .NET 10.

## Requisitos

1. SQL Server con autenticación mixta y **TCP/IP habilitado en el puerto 1433**. SQLOLEDB (V1) no usa memoria compartida.
2. Base creada con el script del curso y login `usr_polimusic`.
3. Visual Studio 2026 con *ASP.NET y desarrollo web* y el componente *Plantillas de proyecto y de elemento de .NET Framework*.
4. Restaurar paquetes NuGet de la solución (la carpeta `packages` no se sube al repositorio).

## Ejecución

- **V1**: sitio de IIS / IIS Express con ASP clásico habilitado. Para subir canciones se amplía `maxRequestEntityAllowed` en la sección `asp` de la configuración.
- **V2 y V3**: abrir `SlnAppPoliMusic.slnx`, elegir el proyecto de inicio y ejecutar con IIS Express. La V3 usa `http://localhost:53403/` y arranca en `Default`, que redirige a `Login` si no hay sesión.

- **V4**: iniciar sin depurar `WebServicePoliMusicV4` y `WebApiPoliMusicRestXMLV4`, y después `WebAppPoliMusicV4`. Las direcciones de los servicios están en el `Web.config` de la aplicación web.

> La V3 normaliza el `HintPath` de `Microsoft.CodeDom.Providers.DotNetCompilerPlatform` con `GetFullPath`. La ruta relativa `..\..\packages\...` supera los 260 caracteres. Sin ese cambio, MSBuild no copia la DLL a `bin` y el sitio falla con *"No se pudo ubicar el tipo de proveedor CodeDom"*.

## Licencia

[MIT](LICENSE) © 2026 zeuspyEC. Trabajo individual de la asignatura Aplicaciones Web Avanzadas (EPN): el código propio es MIT. **No** pasan a ser MIT por estar aquí: Bootstrap y jQuery (MIT de sus autores, ver la cabecera de cada archivo), Modernizr, los scripts de ASP.NET de Microsoft (`Scripts/WebForms`, MSAjax) y los paquetes NuGet, ni el código que generan las plantillas de Visual Studio; todos conservan sus licencias.
