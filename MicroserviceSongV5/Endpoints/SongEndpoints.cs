using System.ComponentModel.DataAnnotations;
using MicroserviceSongV5.Models;
using MicroserviceSongV5.Repositories;
using Microsoft.AspNetCore.Http.HttpResults;

namespace MicroserviceSongV5.Endpoints;

/// <summary>
/// Endpoints CRUD de canciones con el estilo Minimal API.
/// Cumplen el papel del controlador: reciben la petición, validan y llaman al repositorio.
/// </summary>
public static class SongEndpoints
{
    public static RouteGroupBuilder MapSongEndpoints(this IEndpointRouteBuilder app)
    {
        // Grupo de rutas: todos los endpoints comparten el prefijo y la etiqueta de Swagger
        var group = app.MapGroup("/api/songs").WithTags("Songs");

        group.MapGet("/", GetAll).WithName("GetSongs").WithSummary("Lista todas las canciones");
        group.MapGet("/{id:int}", GetById).WithName("GetSongById").WithSummary("Obtiene una canción por su Id");
        group.MapPost("/", Create).WithName("CreateSong").WithSummary("Crea una canción");
        group.MapPut("/{id:int}", Update).WithName("UpdateSong").WithSummary("Actualiza una canción");
        group.MapDelete("/{id:int}", Delete).WithName("DeleteSong").WithSummary("Elimina una canción");
        return group;
    }

    // GET /api/songs -> 200 con la lista
    static async Task<Ok<List<Song>>> GetAll(ISongRepository repository) =>
        TypedResults.Ok(await repository.GetAllAsync());

    // GET /api/songs/{id} -> 200 o 404
    static async Task<Results<Ok<Song>, NotFound>> GetById(int id, ISongRepository repository) =>
        await repository.GetByIdAsync(id) is { } song ? TypedResults.Ok(song) : TypedResults.NotFound();

    // POST /api/songs -> 201 con la cabecera Location, o 400 si los datos no son válidos
    static async Task<Results<Created<Song>, ValidationProblem>> Create(SongRequest request, ISongRepository repository)
    {
        if (Validate(request) is { } errors) return TypedResults.ValidationProblem(errors);
        var song = await repository.AddAsync(new Song { Name = request.Name, Path = request.Path, Plays = request.Plays });
        return TypedResults.Created($"/api/songs/{song.Id}", song);
    }

    // PUT /api/songs/{id} -> 200 con la canción actualizada, 404 o 400
    static async Task<Results<Ok<Song>, NotFound, ValidationProblem>> Update(int id, SongRequest request, ISongRepository repository)
    {
        if (Validate(request) is { } errors) return TypedResults.ValidationProblem(errors);
        return await repository.UpdateAsync(id, request) is { } song ? TypedResults.Ok(song) : TypedResults.NotFound();
    }

    // DELETE /api/songs/{id} -> 204 o 404
    static async Task<Results<NoContent, NotFound>> Delete(int id, ISongRepository repository) =>
        await repository.DeleteAsync(id) ? TypedResults.NoContent() : TypedResults.NotFound();

    // Aplica las reglas [Required], [StringLength] y [Range] del modelo; null si todo es válido
    static Dictionary<string, string[]>? Validate(object model)
    {
        var results = new List<ValidationResult>();
        if (Validator.TryValidateObject(model, new ValidationContext(model), results, validateAllProperties: true)) return null;
        return results
            .GroupBy(r => r.MemberNames.FirstOrDefault() ?? string.Empty)
            .ToDictionary(g => g.Key, g => g.Select(r => r.ErrorMessage ?? "Valor no válido.").ToArray());
    }
}
