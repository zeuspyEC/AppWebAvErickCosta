using MicroserviceSongControllerV5.Data;
using MicroserviceSongControllerV5.Models;
using Microsoft.EntityFrameworkCore;

namespace MicroserviceSongControllerV5.Repositories;

/// <summary>
/// Implementación del repositorio con Entity Framework Core.
/// El DbContext llega por el constructor (inyección de dependencias).
/// </summary>
public class SongRepository(PoliMusicSongContext context) : ISongRepository
{
    // READ: todas las canciones; AsNoTracking evita el seguimiento de cambios en consultas de solo lectura
    public Task<List<Song>> GetAllAsync() =>
        context.Songs.AsNoTracking().OrderBy(s => s.Id).ToListAsync();

    // READ: una canción por su clave primaria (null si no existe)
    public Task<Song?> GetByIdAsync(int id) =>
        context.Songs.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);

    // CREATE: inserta y devuelve la entidad con el Id generado por IDENTITY
    public async Task<Song> AddAsync(Song song)
    {
        context.Songs.Add(song);
        await context.SaveChangesAsync();
        return song;
    }

    // UPDATE: carga la fila, copia los valores nuevos y guarda; null si el Id no existe
    public async Task<Song?> UpdateAsync(int id, SongRequest data)
    {
        var song = await context.Songs.FindAsync(id);
        if (song is null) return null;
        song.Name = data.Name;
        song.Path = data.Path;
        song.Plays = data.Plays;
        await context.SaveChangesAsync();
        return song;
    }

    // DELETE: ExecuteDeleteAsync genera un DELETE directo; devuelve false si no había fila
    public async Task<bool> DeleteAsync(int id) =>
        await context.Songs.Where(s => s.Id == id).ExecuteDeleteAsync() > 0;
}
