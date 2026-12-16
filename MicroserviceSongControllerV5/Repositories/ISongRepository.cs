using MicroserviceSongControllerV5.Models;

namespace MicroserviceSongControllerV5.Repositories;

/// <summary>
/// Contrato de acceso a datos de canciones. Los controladores dependen de esta interfaz
/// y no de Entity Framework, lo que facilita las pruebas y el cambio de implementación.
/// </summary>
public interface ISongRepository
{
    Task<List<Song>> GetAllAsync();
    Task<Song?> GetByIdAsync(int id);
    Task<Song> AddAsync(Song song);
    Task<Song?> UpdateAsync(int id, SongRequest data);
    Task<bool> DeleteAsync(int id);
}
