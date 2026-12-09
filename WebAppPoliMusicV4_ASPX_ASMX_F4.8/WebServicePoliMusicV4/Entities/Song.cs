namespace WebServicePoliMusicV4.Entities
{
    /// <summary>Canción del catálogo (tabla TBL_SONG).</summary>
    public class Song
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Path { get; set; }
        public int? Plays { get; set; }
    }
}
