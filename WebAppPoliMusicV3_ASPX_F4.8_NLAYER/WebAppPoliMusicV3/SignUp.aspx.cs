using System;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Web.UI;
using EntityLayer.PoliMusicV3.Util;

namespace WebAppPoliMusicV3
{
    public partial class SignUp : Page
    {
        private readonly string strConnString = ConfigurationManager.ConnectionStrings["BDD_PoliMusicConnectionString"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void BtnSubmit_Click(object sender, EventArgs e)
        {
            EntityLayer.PoliMusicV3.User user = new EntityLayer.PoliMusicV3.User();
            user.UserName = txtUserName.Text.Trim();
            user.Email = txtEmail.Text.Trim();
            user.Password = txtPassword.Text;
            user.UserType = Constants.ID_USER_NORMAL; // quien se registra solo es usuario normal

            // La fecha es opcional; el control HTML5 "date" la envía como aaaa-MM-dd
            user.Birthday = string.Empty;
            if (txtBirthDate.Text.Trim() != string.Empty)
            {
                DateTime fecha;
                if (!DateTime.TryParseExact(txtBirthDate.Text.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out fecha)
                    || fecha > DateTime.Today || fecha.Year < 1900)
                {
                    MostrarError("La fecha de nacimiento no es válida.");
                    return;
                }
                user.Birthday = fecha.ToString("yyyy-MM-dd");
            }

            // Reglas de negocio en la BLL: campos obligatorios y duplicados
            BLL.PoliMusicV3.User bll = new BLL.PoliMusicV3.User(strConnString);
            string mensaje = bll.FieldsRequiredValidations(user, txtConfirmPassword.Text);
            if (mensaje == string.Empty) mensaje = bll.ValidationsDuplicated(user);
            if (mensaje != string.Empty)
            {
                MostrarError(mensaje);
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
                MostrarError(mensaje);
                return;
            }

            // Nunca se guarda la contraseña en texto plano
            user.Password = Hash.GeneratePasswordHash(user.Password);
            bll.Save(user);
            Response.Redirect("~/Login?registrado=1", false);
        }

        private void MostrarError(string texto)
        {
            lblMessage.Text = Server.HtmlEncode(texto);
            lblMessage.Visible = true;
        }
    }
}
