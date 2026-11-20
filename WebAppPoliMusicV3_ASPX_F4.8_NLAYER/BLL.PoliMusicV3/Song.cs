using System.Data;

namespace BLL.PoliMusicV3
{
    /// <summary>
    /// Reglas de negocio de canciones.
    /// </summary>
    public class Song
    {
        public const int MAX_NOMBRE = 50; // largo de SONG_NAME en la base

        private string strConnectionString;

        public Song(string strConnString)
        {
            strConnectionString = strConnString;
        }

        public DataTable Read(string filtro)
        {
            return new DAL.PoliMusicV3.Song(strConnectionString).Read(filtro == null ? null : filtro.Trim());
        }

        public EntityLayer.PoliMusicV3.Song ReadById(int id)
        {
            return new DAL.PoliMusicV3.Song(strConnectionString).ReadById(id);
        }

        public string Save(EntityLayer.PoliMusicV3.Song song)
        {
            string error = Validar(song);
            if (error != string.Empty) return error;
            new DAL.PoliMusicV3.Song(strConnectionString).Save(song);
            return string.Empty;
        }

        public string Update(EntityLayer.PoliMusicV3.Song song)
        {
            string error = Validar(song);
            if (error != string.Empty) return error;
            if (new DAL.PoliMusicV3.Song(strConnectionString).Update(song) == 0) return "La canción ya no existe.";
            return string.Empty;
        }

        public int Delete(int id)
        {
            return new DAL.PoliMusicV3.Song(strConnectionString).Delete(id);
        }

        public int AddPlay(int id)
        {
            return new DAL.PoliMusicV3.Song(strConnectionString).AddPlay(id);
        }

        private static string Validar(EntityLayer.PoliMusicV3.Song song)
        {
            song.SongName = (song.SongName ?? string.Empty).Trim();
            if (song.SongName == string.Empty) return "El nombre de la canción es obligatorio.";
            if (song.SongName.Length > MAX_NOMBRE) return "El nombre admite máximo " + MAX_NOMBRE + " caracteres.";
            if (string.IsNullOrEmpty(song.SongPath)) return "Falta el archivo de la canción.";
            return string.Empty;
        }
    }
}
