# AppWebAvErickCosta – PoliMusic

Aplicaciones Web Avanzadas · EPN – FIS · GR2SW · Erick Costa

Tres versiones de la aplicación PoliMusic sobre la misma base `BDD_PoliMusic` (SQL Server):

| Carpeta | Laboratorio | Tecnología | Arquitectura |
|---|---|---|---|
| `webapppolimusicv1_asp` | Lab 02 | ASP clásico (VBScript + ADO, proveedor SQLOLEDB) | Páginas sueltas |
| `WebAppPoliMusicV2_ASPX_F2.0` | Lab 03 | ASP.NET Web Forms, .NET Framework 2.0 | Monolítica de una capa |
| `WebAppPoliMusicV3_ASPX_F4.8_NLAYER` | Lab 04 | ASP.NET Web Forms, .NET Framework 4.8 | N-Layer |

La solución `SlnAppPoliMusic.slnx` agrupa la V2 y los cuatro proyectos de la V3.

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

## Requisitos

1. SQL Server con autenticación mixta y **TCP/IP habilitado en el puerto 1433**. SQLOLEDB (V1) no usa memoria compartida.
2. Base creada con el script del curso y login `usr_polimusic`.
3. Visual Studio 2026 con *ASP.NET y desarrollo web* y el componente *Plantillas de proyecto y de elemento de .NET Framework*.
4. Restaurar paquetes NuGet de la solución (la carpeta `packages` no se sube al repositorio).

## Ejecución

- **V1**: sitio de IIS / IIS Express con ASP clásico habilitado. Para subir canciones se amplía `maxRequestEntityAllowed` en la sección `asp` de la configuración.
- **V2 y V3**: abrir `SlnAppPoliMusic.slnx`, elegir el proyecto de inicio y ejecutar con IIS Express. La V3 usa `http://localhost:53403/` y arranca en `Default`, que redirige a `Login` si no hay sesión.

> La V3 normaliza el `HintPath` de `Microsoft.CodeDom.Providers.DotNetCompilerPlatform` con `GetFullPath`. La ruta relativa `..\..\packages\...` supera los 260 caracteres. Sin ese cambio, MSBuild no copia la DLL a `bin` y el sitio falla con *"No se pudo ubicar el tipo de proveedor CodeDom"*.
