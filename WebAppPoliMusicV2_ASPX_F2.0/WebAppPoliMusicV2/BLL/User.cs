using System.Data;
using System.Text.RegularExpressions;

namespace WebAppPoliMusicV2.BLL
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

        public int Save(Entities.User user)
        {
            return new DAL.User(strConnectionString).Save(user);
        }

        public DataTable Read()
        {
            return new DAL.User(strConnectionString).Read();
        }

        public int Update(Entities.User user)
        {
            return new DAL.User(strConnectionString).Update(user);
        }

        public int Delete(int id)
        {
            return new DAL.User(strConnectionString).Delete(id);
        }

        public DataTable AuthenticateUser(string login, string password)
        {
            return new DAL.User(strConnectionString).AuthenticateUser(login, Util.Hash.GeneratePasswordHash(password));
        }

        public int CheckExistUser(string userName)
        {
            return new DAL.User(strConnectionString).CheckExistUser(userName);
        }

        public int CheckExistEmail(string email)
        {
            return new DAL.User(strConnectionString).CheckExistEmail(email);
        }

        public string ValidationsDuplicated(Entities.User user)
        {
            if (CheckExistUser(user.UserName) != 0) return "Ese nombre de usuario ya está registrado.";
            if (CheckExistEmail(user.Email) != 0) return "Ese correo ya está en uso.";
            return string.Empty;
        }

        public string FieldsRequiredValidations(Entities.User user, string confirmPassword)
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
        /// Valida el formato del correo. La versión de la guía usaba IdnMapping y una
        /// función local, que no existen en .NET Framework 2.0.
        /// </summary>
        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrEmpty(email) || email.Length > 50) return false;
            return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.IgnoreCase);
        }
    }
}
