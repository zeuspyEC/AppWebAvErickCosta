using MicroserviceSongControllerV5.Models;
using MicroserviceSongControllerV5.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace MicroserviceSongControllerV5.Controllers;

/// <summary>
/// Controlador REST de canciones (estilo Controllers).
/// [ApiController] valida el modelo automáticamente: si SongRequest no cumple sus reglas
/// responde 400 con ValidationProblemDetails sin entrar al método.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class SongsController(ISongRepository repository) : ControllerBase
{
    // La dependencia ISongRepository llega por el constructor (registrada con AddScoped en Program.cs)

    /// <summary>Lista todas las canciones.</summary>
    [HttpGet]
    [ProducesResponseType<List<Song>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<Song>>> GetAll() => Ok(await repository.GetAllAsync());

    /// <summary>Obtiene una canción por su Id.</summary>
    [HttpGet("{id:int}", Name = "GetSongById")]
    [ProducesResponseType<Song>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Song>> GetById(int id) =>
        await repository.GetByIdAsync(id) is { } song ? Ok(song) : NotFound();

    /// <summary>Crea una canción; responde 201 con la cabecera Location.</summary>
    [HttpPost]
    [ProducesResponseType<Song>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Song>> Create(SongRequest request)
    {
        var song = await repository.AddAsync(new Song { Name = request.Name, Path = request.Path, Plays = request.Plays });
        return CreatedAtRoute("GetSongById", new { id = song.Id }, song);
    }

    /// <summary>Actualiza una canción existente.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType<Song>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Song>> Update(int id, SongRequest request) =>
        await repository.UpdateAsync(id, request) is { } song ? Ok(song) : NotFound();

    /// <summary>Elimina una canción.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id) =>
        await repository.DeleteAsync(id) ? NoContent() : NotFound();
}
