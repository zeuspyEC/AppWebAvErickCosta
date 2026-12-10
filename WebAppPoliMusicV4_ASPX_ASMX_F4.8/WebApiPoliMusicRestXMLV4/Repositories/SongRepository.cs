using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using WebApiPoliMusicRestXMLV4.Models;

namespace WebApiPoliMusicRestXMLV4.Repositories
{
    /// <summary>Acceso a TBL_SONG con SqlClient y consultas parametrizadas.</summary>
    public class SongRepository
    {
        private const string SQL_SELECT = "SELECT ID_SONG, SONG_NAME, SONG_PATH, PLAYS FROM TBL_SONG";

        private readonly string connectionString;

        public SongRepository()
        {
            connectionString = ConfigurationManager.ConnectionStrings["BDD_PoliMusicConnectionString"].ConnectionString;
        }

        public List<Song> GetSongs()
        {
            List<Song> songs = new List<Song>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(SQL_SELECT + " ORDER BY ID_SONG", connection))
            {
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        songs.Add(ToSong(reader));
                    }
                }
            }

            return songs;
        }

        public Song GetSongById(int id)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(SQL_SELECT + " WHERE ID_SONG = @Id", connection))
            {
                command.Parameters.AddWithValue("@Id", id);
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    return reader.Read() ? ToSong(reader) : null;
                }
            }
        }

        /// <summary>Inserta la canción y devuelve el ID_SONG que generó la base.</summary>
        public int AddSong(Song song)
        {
            const string sql = "INSERT INTO TBL_SONG (SONG_NAME, SONG_PATH, PLAYS) VALUES (@SongName, @SongPath, @Plays); " +
                               "SELECT CAST(SCOPE_IDENTITY() AS int)";

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                AddSongParameters(command, song);
                connection.Open();
                return (int)command.ExecuteScalar();
            }
        }

        public int UpdateSong(Song song)
        {
            const string sql = "UPDATE TBL_SONG SET SONG_NAME = @SongName, SONG_PATH = @SongPath, PLAYS = @Plays WHERE ID_SONG = @Id";

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                AddSongParameters(command, song);
                command.Parameters.AddWithValue("@Id", song.Id);
                connection.Open();
                return command.ExecuteNonQuery();
            }
        }

        public int DeleteSong(int id)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand("DELETE FROM TBL_SONG WHERE ID_SONG = @Id", connection))
            {
                command.Parameters.AddWithValue("@Id", id);
                connection.Open();
                return command.ExecuteNonQuery();
            }
        }

        private static void AddSongParameters(SqlCommand command, Song song)
        {
            command.Parameters.AddWithValue("@SongName", song.Name);
            command.Parameters.AddWithValue("@SongPath", song.Path);
            command.Parameters.AddWithValue("@Plays", song.Plays ?? (object)DBNull.Value);
        }

        private static Song ToSong(SqlDataReader reader)
        {
            return new Song
            {
                Id = Convert.ToInt32(reader["ID_SONG"]),
                Name = Convert.ToString(reader["SONG_NAME"]),
                Path = Convert.ToString(reader["SONG_PATH"]),
                Plays = reader["PLAYS"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["PLAYS"])
            };
        }
    }
}
