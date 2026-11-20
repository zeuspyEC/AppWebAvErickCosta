using System.Data;

namespace WebAppPoliMusicV2.BLL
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
            return new DAL.Song(strConnectionString).Read(filtro == null ? null : filtro.Trim());
        }

        public Entities.Song ReadById(int id)
        {
            return new DAL.Song(strConnectionString).ReadById(id);
        }

        public string Save(Entities.Song song)
        {
            string error = Validar(song);
            if (error != string.Empty) return error;
            new DAL.Song(strConnectionString).Save(song);
            return string.Empty;
        }

        public string Update(Entities.Song song)
        {
            string error = Validar(song);
            if (error != string.Empty) return error;
            if (new DAL.Song(strConnectionString).Update(song) == 0) return "La canción ya no existe.";
            return string.Empty;
        }

        public int Delete(int id)
        {
            return new DAL.Song(strConnectionString).Delete(id);
        }

        public int AddPlay(int id)
        {
            return new DAL.Song(strConnectionString).AddPlay(id);
        }

        private static string Validar(Entities.Song song)
        {
            song.SongName = (song.SongName ?? string.Empty).Trim();
            if (song.SongName == string.Empty) return "El nombre de la canción es obligatorio.";
            if (song.SongName.Length > MAX_NOMBRE) return "El nombre admite máximo " + MAX_NOMBRE + " caracteres.";
            if (string.IsNullOrEmpty(song.SongPath)) return "Falta el archivo de la canción.";
            return string.Empty;
        }
    }
}
