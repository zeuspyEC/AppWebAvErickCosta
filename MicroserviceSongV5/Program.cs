using MicroserviceSongV5.Data;
using MicroserviceSongV5.Endpoints;
using MicroserviceSongV5.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1) Servicios del contenedor de inyección de dependencias
// DbContext con la cadena "PoliMusicSong" de appsettings.json (ciclo de vida Scoped)
builder.Services.AddDbContext<PoliMusicSongContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("PoliMusicSong")));

// Repositorio: la interfaz se resuelve con su implementación en cada petición
builder.Services.AddScoped<ISongRepository, SongRepository>();

// Documento OpenAPI que genera ASP.NET Core (/openapi/v1.json)
builder.Services.AddOpenApi(options => options.AddDocumentTransformer((document, context, cancellationToken) =>
{
    document.Info.Title = "MicroserviceSongV5 - PoliMusic (Minimal API)";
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
        options.SwaggerEndpoint("/openapi/v1.json", "MicroserviceSongV5 v1");
        options.DocumentTitle = "MicroserviceSongV5 - Swagger UI";
    });
}

// La raíz lleva a Swagger UI para facilitar las pruebas
app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();

// 3) Endpoints CRUD de canciones (Endpoints/SongEndpoints.cs)
app.MapSongEndpoints();

app.Run();
