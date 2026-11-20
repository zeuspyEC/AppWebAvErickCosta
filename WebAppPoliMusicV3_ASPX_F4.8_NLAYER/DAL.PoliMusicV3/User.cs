using System;
using System.Data;
using System.Data.SqlClient;

namespace DAL.PoliMusicV3
{
    /// <summary>
    /// Acceso a datos de TBL_USER. Todas las consultas son parametrizadas.
    /// </summary>
    public class User
    {
        private string strConnectionString;

        public User(string strConnString)
        {
            strConnectionString = strConnString;
        }

        public int Save(EntityLayer.PoliMusicV3.User user)
        {
            bool tieneFecha = !string.IsNullOrEmpty(user.Birthday);
            bool tieneFoto = !string.IsNullOrEmpty(user.Photo);

            using (SqlConnection con = new SqlConnection(strConnectionString))
            using (SqlCommand cmd = new SqlCommand())
            {
                string columnas = "[USERNAME], [PASSWORD], [EMAIL], [USER_TYPE]";
                string valores = "@USERNAME, @PASSWORD, @EMAIL, @USER_TYPE";
                if (tieneFecha) { columnas += ", [BIRTHDAY]"; valores += ", @BIRTHDAY"; }
                if (tieneFoto) { columnas += ", [USER_PHOTO]"; valores += ", @USER_PHOTO"; }

                cmd.CommandText = "INSERT INTO [TBL_USER](" + columnas + ") VALUES(" + valores + ")";
                cmd.Parameters.AddWithValue("@USERNAME", user.UserName);
                cmd.Parameters.AddWithValue("@PASSWORD", user.Password);
                cmd.Parameters.AddWithValue("@EMAIL", user.Email);
                cmd.Parameters.AddWithValue("@USER_TYPE", user.UserType);
                if (tieneFecha)
                {
                    // Se envía como DateTime y no como texto: así no depende del
                    // idioma/DATEFORMAT del servidor (el script original falló por eso)
                    cmd.Parameters.Add("@BIRTHDAY", SqlDbType.DateTime).Value =
                        DateTime.ParseExact(user.Birthday, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
                }
                if (tieneFoto)
                {
                    cmd.Parameters.AddWithValue("@USER_PHOTO", user.Photo);
                }
                cmd.Connection = con;
                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public int CheckExistUser(string userName)
        {
            using (SqlConnection con = new SqlConnection(strConnectionString))
            using (SqlCommand cmd = new SqlCommand("SELECT [ID_USER] FROM [TBL_USER] WHERE [USERNAME] = @USERNAME", con))
            {
                cmd.Parameters.AddWithValue("@USERNAME", userName);
                con.Open();
                object returnValue = cmd.ExecuteScalar();
                return (returnValue == null) ? 0 : (int)returnValue;
            }
        }

        public int CheckExistEmail(string email)
        {
            using (SqlConnection con = new SqlConnection(strConnectionString))
            using (SqlCommand cmd = new SqlCommand("SELECT [ID_USER] FROM [TBL_USER] WHERE [EMAIL] = @EMAIL", con))
            {
                cmd.Parameters.AddWithValue("@EMAIL", email);
                con.Open();
                object returnValue = cmd.ExecuteScalar();
                return (returnValue == null) ? 0 : (int)returnValue;
            }
        }

        public DataTable Read()
        {
            DataTable dtUser = new DataTable();
            using (SqlConnection con = new SqlConnection(strConnectionString))
            using (SqlCommand cmd = new SqlCommand("SELECT [ID_USER], [USERNAME], [EMAIL], [BIRTHDAY], [USER_PHOTO], [USER_TYPE] FROM [TBL_USER]", con))
            using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
            {
                sda.Fill(dtUser);
                return dtUser;
            }
        }

        public int Update(EntityLayer.PoliMusicV3.User user)
        {
            using (SqlConnection con = new SqlConnection(strConnectionString))
            using (SqlCommand cmd = new SqlCommand())
            {
                string sentence = "UPDATE [TBL_USER] SET [USERNAME] = @USERNAME, [USER_TYPE] = @USER_TYPE, [EMAIL] = @EMAIL";
                if (!string.IsNullOrEmpty(user.Password)) sentence += ", [PASSWORD] = @PASSWORD";
                if (!string.IsNullOrEmpty(user.Birthday)) sentence += ", [BIRTHDAY] = @BIRTHDAY";
                if (!string.IsNullOrEmpty(user.Photo)) sentence += ", [USER_PHOTO] = @USER_PHOTO";
                sentence += " WHERE [ID_USER] = @ID_USER";

                cmd.CommandText = sentence;
                cmd.Parameters.AddWithValue("@ID_USER", user.ID);
                cmd.Parameters.AddWithValue("@USERNAME", user.UserName);
                cmd.Parameters.AddWithValue("@USER_TYPE", user.UserType);
                cmd.Parameters.AddWithValue("@EMAIL", user.Email);
                if (!string.IsNullOrEmpty(user.Password)) cmd.Parameters.AddWithValue("@PASSWORD", user.Password);
                if (!string.IsNullOrEmpty(user.Birthday))
                {
                    cmd.Parameters.Add("@BIRTHDAY", SqlDbType.DateTime).Value =
                        DateTime.ParseExact(user.Birthday, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
                }
                if (!string.IsNullOrEmpty(user.Photo)) cmd.Parameters.AddWithValue("@USER_PHOTO", user.Photo);
                cmd.Connection = con;
                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public int Delete(int idUser)
        {
            using (SqlConnection con = new SqlConnection(strConnectionString))
            using (SqlCommand cmd = new SqlCommand("DELETE [TBL_USER] WHERE [ID_USER] = @ID_USER", con))
            {
                cmd.Parameters.AddWithValue("@ID_USER", idUser);
                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Busca el usuario por nombre y hash de contraseña. Devuelve una tabla vacía si no coincide.
        /// </summary>
        public DataTable AuthenticateUser(string login, string passwordHash)
        {
            DataTable dtUser = new DataTable();
            using (SqlConnection con = new SqlConnection(strConnectionString))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT [ID_USER], [USERNAME], [EMAIL], [BIRTHDAY], [USER_PHOTO], [USER_TYPE] " +
                "FROM [TBL_USER] WHERE [USERNAME] = @USERNAME AND [PASSWORD] = @PASSWORD", con))
            using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.AddWithValue("@USERNAME", login);
                cmd.Parameters.AddWithValue("@PASSWORD", passwordHash);
                sda.Fill(dtUser);
                return dtUser;
            }
        }
    }
}
