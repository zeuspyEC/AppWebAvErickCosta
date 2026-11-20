using System.Data;
using System.Text.RegularExpressions;

namespace BLL.PoliMusicV3
{
    /// <summary>
    /// Reglas de negocio de usuarios: validaciones antes de llegar a la base de datos.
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
            return new DAL.PoliMusicV3.User(strConnectionString).Save(user);
        }

        public DataTable Read()
        {
            return new DAL.PoliMusicV3.User(strConnectionString).Read();
        }

        public int Update(EntityLayer.PoliMusicV3.User user)
        {
            return new DAL.PoliMusicV3.User(strConnectionString).Update(user);
        }

        public int Delete(int id)
        {
            return new DAL.PoliMusicV3.User(strConnectionString).Delete(id);
        }

        public DataTable AuthenticateUser(string login, string password)
        {
            return new DAL.PoliMusicV3.User(strConnectionString).AuthenticateUser(login, EntityLayer.PoliMusicV3.Util.Hash.GeneratePasswordHash(password));
        }

        public int CheckExistUser(string userName)
        {
            return new DAL.PoliMusicV3.User(strConnectionString).CheckExistUser(userName);
        }

        public int CheckExistEmail(string email)
        {
            return new DAL.PoliMusicV3.User(strConnectionString).CheckExistEmail(email);
        }

        public string ValidationsDuplicated(EntityLayer.PoliMusicV3.User user)
        {
            if (CheckExistUser(user.UserName) != 0) return "Ese nombre de usuario ya está registrado.";
            if (CheckExistEmail(user.Email) != 0) return "Ese correo ya está en uso.";
            return string.Empty;
        }

        public string FieldsRequiredValidations(EntityLayer.PoliMusicV3.User user, string confirmPassword)
        {
            if (string.IsNullOrEmpty(user.UserName)) return "El nombre de usuario es obligatorio.";
            if (!Regex.IsMatch(user.UserName, @"^[A-Za-z0-9._-]{3,50}$"))
                return "El usuario debe tener de 3 a 50 caracteres: letras, números, punto, guion o guion bajo.";
            if (string.IsNullOrEmpty(user.Email)) return "El correo es obligatorio.";
            if (!IsValidEmail(user.Email)) return "El correo no es válido.";
            if (string.IsNullOrEmpty(user.Password)) return "La contraseña es obligatoria.";
            if (user.Password.Length < 8) return "La contraseña debe tener al menos 8 caracteres.";
            if (user.Password != confirmPassword) return "Las contraseñas no coinciden.";
            return string.Empty;
        }

        /// <summary>
        /// Valida el formato del correo electrónico.
        /// </summary>
        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrEmpty(email) || email.Length > 50) return false;
            return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.IgnoreCase);
        }
    }
}
