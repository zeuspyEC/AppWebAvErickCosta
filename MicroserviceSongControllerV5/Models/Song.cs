using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MicroserviceSongControllerV5.Models;

/// <summary>
/// Entidad que representa una fila de la tabla TBL_SONG de BDD_PoliMusic_Song.
/// Los atributos [Table] y [Column] enlazan los nombres de C# con los de SQL Server.
/// </summary>
[Table("TBL_SONG")]
public class Song
{
    /// <summary>Identificador generado por SQL Server (IDENTITY).</summary>
    [Key]
    [Column("ID_SONG")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    /// <summary>Nombre de la canción (varchar(50), obligatorio).</summary>
    [Required, MaxLength(50)]
    [Column("SONG_NAME", TypeName = "varchar(50)")]
    public string Name { get; set; } = string.Empty;

    /// <summary>Ruta del archivo de audio (varchar(255), obligatorio).</summary>
    [Required, MaxLength(255)]
    [Column("SONG_PATH", TypeName = "varchar(255)")]
    public string Path { get; set; } = string.Empty;

    /// <summary>Número de reproducciones; admite NULL como en la tabla.</summary>
    [Column("PLAYS")]
    public int? Plays { get; set; }
}
