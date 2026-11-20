using System.Data;
using System.Data.SqlClient;

namespace DAL.PoliMusicV3
{
    /// <summary>
    /// Acceso a datos de TBL_SONG.
    /// </summary>
    public class Song
    {
        private const string COLUMNAS = "[ID_SONG], [SONG_NAME], [SONG_PATH], ISNULL([PLAYS], 0) AS [PLAYS]";
        private string strConnectionString;

        public Song(string strConnString)
        {
            strConnectionString = strConnString;
        }

        /// <summary>Lista las canciones; si se envía un texto filtra por nombre.</summary>
        public DataTable Read(string filtro)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(strConnectionString))
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = con;
                if (string.IsNullOrEmpty(filtro))
                {
                    cmd.CommandText = "SELECT " + COLUMNAS + " FROM [TBL_SONG] ORDER BY [ID_SONG]";
                }
                else
                {
                    cmd.CommandText = "SELECT " + COLUMNAS + " FROM [TBL_SONG] WHERE [SONG_NAME] LIKE @FILTRO ORDER BY [ID_SONG]";
                    cmd.Parameters.AddWithValue("@FILTRO", "%" + filtro + "%");
                }
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }
                return dt;
            }
        }

        public EntityLayer.PoliMusicV3.Song ReadById(int id)
        {
            using (SqlConnection con = new SqlConnection(strConnectionString))
            using (SqlCommand cmd = new SqlCommand("SELECT " + COLUMNAS + " FROM [TBL_SONG] WHERE [ID_SONG] = @ID_SONG", con))
            {
                cmd.Parameters.AddWithValue("@ID_SONG", id);
                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (!dr.Read()) return null;
                    return new EntityLayer.PoliMusicV3.Song(dr.GetInt32(0), dr.GetString(1), dr.GetString(2), dr.GetInt32(3));
                }
            }
        }

        public int Save(EntityLayer.PoliMusicV3.Song song)
        {
            using (SqlConnection con = new SqlConnection(strConnectionString))
            using (SqlCommand cmd = new SqlCommand("INSERT INTO [TBL_SONG] ([SONG_NAME], [SONG_PATH], [PLAYS]) VALUES (@NAME, @PATH, 0)", con))
            {
                cmd.Parameters.AddWithValue("@NAME", song.SongName);
                cmd.Parameters.AddWithValue("@PATH", song.SongPath);
                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public int Update(EntityLayer.PoliMusicV3.Song song)
        {
            using (SqlConnection con = new SqlConnection(strConnectionString))
            using (SqlCommand cmd = new SqlCommand("UPDATE [TBL_SONG] SET [SONG_NAME] = @NAME, [SONG_PATH] = @PATH WHERE [ID_SONG] = @ID_SONG", con))
            {
                cmd.Parameters.AddWithValue("@NAME", song.SongName);
                cmd.Parameters.AddWithValue("@PATH", song.SongPath);
                cmd.Parameters.AddWithValue("@ID_SONG", song.ID);
                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Elimina la canción y sus relaciones (álbumes, artistas, playlists) en una transacción:
        /// o se borra todo o no se borra nada.
        /// </summary>
        public int Delete(int id)
        {
            string[] tablas = { "TBL_PLAYLIST_SONG", "TBL_TRACKLIST", "TBL_PLAYER", "TBL_SONG" };
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                con.Open();
                using (SqlTransaction tx = con.BeginTransaction())
                {
                    int filas = 0;
                    foreach (string tabla in tablas)
                    {
                        using (SqlCommand cmd = new SqlCommand("DELETE FROM [" + tabla + "] WHERE [ID_SONG] = @ID_SONG", con, tx))
                        {
                            cmd.Parameters.AddWithValue("@ID_SONG", id);
                            filas = cmd.ExecuteNonQuery();
                        }
                    }
                    tx.Commit();
                    return filas; // filas borradas de TBL_SONG
                }
            }
        }

        public int AddPlay(int id)
        {
            using (SqlConnection con = new SqlConnection(strConnectionString))
            using (SqlCommand cmd = new SqlCommand("UPDATE [TBL_SONG] SET [PLAYS] = ISNULL([PLAYS], 0) + 1 WHERE [ID_SONG] = @ID_SONG", con))
            {
                cmd.Parameters.AddWithValue("@ID_SONG", id);
                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }
    }
}
