using System.Xml.Serialization;

namespace WebAppPoliMusicV4.Models
{
    /// <summary>Canción recibida desde la Web API; equivale al elemento Song del XML.</summary>
    [XmlType("Song")]
    public class SongModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Path { get; set; }
        public int? Plays { get; set; }
    }
}
