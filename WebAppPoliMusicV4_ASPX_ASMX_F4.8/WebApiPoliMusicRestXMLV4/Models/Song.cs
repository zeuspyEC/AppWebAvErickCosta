using System.ComponentModel.DataAnnotations;

namespace WebApiPoliMusicRestXMLV4.Models
{
    /// <summary>Canción del catálogo (tabla TBL_SONG).</summary>
    public class Song
    {
        /// <summary>Identificador generado por la base de datos (ID_SONG).</summary>
        public int Id { get; set; }

        /// <summary>Nombre de la canción (SONG_NAME).</summary>
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(50, ErrorMessage = "El nombre admite hasta 50 caracteres")]
        public string Name { get; set; }

        /// <summary>Ruta del archivo de audio (SONG_PATH).</summary>
        [Required(ErrorMessage = "La ruta es obligatoria")]
        [StringLength(255, ErrorMessage = "La ruta admite hasta 255 caracteres")]
        public string Path { get; set; }

        /// <summary>Número de reproducciones; admite nulo (PLAYS).</summary>
        public int? Plays { get; set; }
    }
}
