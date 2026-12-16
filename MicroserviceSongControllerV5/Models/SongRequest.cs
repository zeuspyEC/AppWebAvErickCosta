using System.ComponentModel.DataAnnotations;

namespace MicroserviceSongControllerV5.Models;

/// <summary>
/// Datos que el cliente envía para crear o actualizar una canción.
/// Se separa de la entidad para que el cliente no pueda fijar el Id (lo asigna la base).
/// </summary>
public class SongRequest
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(50, MinimumLength = 1, ErrorMessage = "El nombre admite de 1 a 50 caracteres.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "La ruta es obligatoria.")]
    [StringLength(255, MinimumLength = 1, ErrorMessage = "La ruta admite de 1 a 255 caracteres.")]
    public string Path { get; set; } = string.Empty;

    [Range(0, int.MaxValue, ErrorMessage = "Las reproducciones no pueden ser negativas.")]
    public int? Plays { get; set; }
}
