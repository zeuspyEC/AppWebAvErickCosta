using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.Services;
using WebServicePoliMusicV4.Entities;

namespace WebServicePoliMusicV4
{
    /// <summary>Servicio web SOAP + XML con las operaciones CRUD de TBL_SONG.</summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [ToolboxItem(false)]
    public class WebServiceSong : WebService
    {
        private const string SQL_SELECT = "SELECT ID_SONG, SONG_NAME, SONG_PATH, PLAYS FROM TBL_SONG ORDER BY ID_SONG";

        [WebMethod(Description = "Devuelve todas las canciones en un DataSet")]
        public DataSet ReadDataSet()
        {
            using (SqlConnection conn = CrearConexion())
            using (SqlDataAdapter sda = new SqlDataAdapter(SQL_SELECT, conn))
            {
                DataSet ds = new DataSet();
                sda.Fill(ds);
                return ds;
            }
        }

        [WebMethod(Description = "Devuelve todas las canciones como lista de objetos Song")]
        public List<Song> Read()
        {
            List<Song> songs = new List<Song>();
            using (SqlConnection conn = CrearConexion())
            using (SqlCommand cmd = new SqlCommand(SQL_SELECT, conn))
            {
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        songs.Add(new Song
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Path = reader.GetString(2),
                            // PLAYS admite NULL: Create no lo asigna
                            Plays = reader.IsDBNull(3) ? (int?)null : reader.GetInt32(3)
                        });
                    }
                }
            }
            return songs;
        }

        [WebMethod(Description = "Inserta una canción y devuelve las filas afectadas")]
        public int Create(string name, string path)
        {
            return Ejecutar("INSERT INTO TBL_SONG (SONG_NAME, SONG_PATH) VALUES (@SONG_NAME, @SONG_PATH)",
                new SqlParameter("@SONG_NAME", name),
                new SqlParameter("@SONG_PATH", path));
        }

        [WebMethod(Description = "Actualiza una canción y devuelve las filas afectadas")]
        public int Update(int idSong, string name, string path)
        {
            return Ejecutar("UPDATE TBL_SONG SET SONG_NAME = @SONG_NAME, SONG_PATH = @SONG_PATH WHERE ID_SONG = @ID_SONG",
                new SqlParameter("@ID_SONG", idSong),
                new SqlParameter("@SONG_NAME", name),
                new SqlParameter("@SONG_PATH", path));
        }

        [WebMethod(Description = "Elimina una canción y devuelve las filas afectadas")]
        public int Delete(int idSong)
        {
            return Ejecutar("DELETE FROM TBL_SONG WHERE ID_SONG = @ID_SONG",
                new SqlParameter("@ID_SONG", idSong));
        }

        private static SqlConnection CrearConexion()
        {
            return new SqlConnection(ConfigurationManager.ConnectionStrings["BDD_PoliMusicConnectionString"].ConnectionString);
        }

        private static int Ejecutar(string sql, params SqlParameter[] parametros)
        {
            using (SqlConnection conn = CrearConexion())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddRange(parametros);
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }
    }
}
