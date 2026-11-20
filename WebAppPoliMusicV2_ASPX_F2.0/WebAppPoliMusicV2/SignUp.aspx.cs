using System;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Web.UI;

namespace WebAppPoliMusicV2
{
    public partial class SignUp : Page
    {
        private readonly string strConnString = ConfigurationManager.ConnectionStrings["BDD_PoliMusicConnectionString"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void BtnSubmit_Click(object sender, EventArgs e)
        {
            Entities.User user = new Entities.User();
            user.UserName = txtUserName.Text.Trim();
            user.Email = txtEmail.Text.Trim();
            user.Password = txtPassword.Text;
            user.UserType = Util.Constants.ID_USER_NORMAL; // quien se registra solo es usuario normal

            // La fecha es opcional, pero si se escribe debe ser válida (antes se ignoraba en silencio)
            user.Birthday = string.Empty;
            if (txtBirthDate.Text.Trim() != string.Empty)
            {
                DateTime fecha;
                if (!DateTime.TryParseExact(txtBirthDate.Text.Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out fecha)
                    || fecha > DateTime.Today || fecha.Year < 1900)
                {
                    lblMessage.Text = "La fecha de nacimiento debe tener el formato dd/MM/aaaa.";
                    return;
                }
                user.Birthday = fecha.ToString("yyyy-MM-dd");
            }

            BLL.User bll = new BLL.User(strConnString);
            string mensaje = bll.FieldsRequiredValidations(user, txtConfirmPassword.Text);
            if (mensaje == string.Empty) mensaje = bll.ValidationsDuplicated(user);
            if (mensaje != string.Empty)
            {
                lblMessage.Text = mensaje;
                return;
            }

            // Foto: la subida por el usuario o una copia de default.jpg con su nombre
            string carpeta = ConfigurationManager.AppSettings["userPhotoPath"];
            string nombreFoto = user.UserName.ToLower().Replace(".", "-");
            FileManagement archivos = new FileManagement();
            if (fupPhoto.HasFile)
            {
                mensaje = archivos.SaveImageOnServer(fupPhoto, carpeta, nombreFoto);
                user.Photo = carpeta + nombreFoto + Path.GetExtension(fupPhoto.FileName).ToLower();
            }
            else
            {
                mensaje = archivos.SaveDefaultImageOnServer(carpeta, nombreFoto);
                user.Photo = carpeta + nombreFoto + ".jpg";
            }
            if (mensaje != string.Empty)
            {
                lblMessage.Text = mensaje;
                return;
            }

            // Nunca se guarda la contraseña en texto plano
            user.Password = Util.Hash.GeneratePasswordHash(user.Password);
            bll.Save(user);
            Response.Redirect("~/Login.aspx?registrado=1", false);
        }
    }
}
