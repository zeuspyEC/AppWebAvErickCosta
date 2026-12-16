using MicroserviceSongControllerV5.Data;
using MicroserviceSongControllerV5.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1) Servicios del contenedor de inyección de dependencias
// Controladores: habilita SongsController y la validación automática de [ApiController]
builder.Services.AddControllers();

// DbContext con la cadena "PoliMusicSong" de appsettings.json (ciclo de vida Scoped)
builder.Services.AddDbContext<PoliMusicSongContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("PoliMusicSong")));

// Interfaz e implementación: el controlador recibe ISongRepository por su constructor
builder.Services.AddScoped<ISongRepository, SongRepository>();

// Documento OpenAPI que genera ASP.NET Core (/openapi/v1.json)
builder.Services.AddOpenApi(options => options.AddDocumentTransformer((document, context, cancellationToken) =>
{
    document.Info.Title = "MicroserviceSongControllerV5 - PoliMusic (Controllers)";
    document.Info.Description = "CRUD de canciones de TBL_SONG. Erick.Costa";
    return Task.CompletedTask;
}));

var app = builder.Build();

// 2) Canalización de peticiones HTTP
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    // Swagger UI lee el documento OpenAPI anterior y permite probar los endpoints
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "MicroserviceSongControllerV5 v1");
        options.DocumentTitle = "MicroserviceSongControllerV5 - Swagger UI";
    });
}

app.UseAuthorization();

// La raíz lleva a Swagger UI para facilitar las pruebas
app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();

// 3) Rutas de los controladores ([Route("api/[controller]")] -> /api/songs)
app.MapControllers();

app.Run();
