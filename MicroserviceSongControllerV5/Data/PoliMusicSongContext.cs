using MicroserviceSongControllerV5.Models;
using Microsoft.EntityFrameworkCore;

namespace MicroserviceSongControllerV5.Data;

/// <summary>
/// Contexto de Entity Framework Core para la base BDD_PoliMusic_Song.
/// Se registra en Program.cs con AddDbContext, por lo que el contenedor de dependencias
/// crea una instancia por petición HTTP (ciclo de vida Scoped).
/// </summary>
public class PoliMusicSongContext(DbContextOptions<PoliMusicSongContext> options) : DbContext(options)
{
    /// <summary>Conjunto de canciones, mapeado a TBL_SONG.</summary>
    public DbSet<Song> Songs => Set<Song>();
}
