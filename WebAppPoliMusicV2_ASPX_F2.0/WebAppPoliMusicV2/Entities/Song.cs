namespace WebAppPoliMusicV2.Entities
{
    /// <summary>
    /// Canción de PoliMusic (tabla TBL_SONG).
    /// </summary>
    public class Song
    {
        public Song()
        {
        }

        public Song(int id, string songName, string songPath, int plays)
        {
            ID = id;
            SongName = songName;
            SongPath = songPath;
            Plays = plays;
        }

        public int ID { get; set; }
        public string SongName { get; set; }

        /// <summary>Ruta virtual del archivo, por ejemplo ~/songFiles/cancion.mp3</summary>
        public string SongPath { get; set; }

        public int Plays { get; set; }
    }
}
