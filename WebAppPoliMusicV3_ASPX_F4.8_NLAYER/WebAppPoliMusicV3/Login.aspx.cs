using System;
using System.Configuration;
using System.Data;
using System.Web.Security;
using System.Web.UI;
using EntityLayer.PoliMusicV3.Util;

namespace WebAppPoliMusicV3
{
    public partial class Login : Page
    {
        private readonly string strConnString = ConfigurationManager.ConnectionStrings["BDD_PoliMusicConnectionString"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            // Los Attributes viajan en el ViewState: sin esto, tras un intento fallido la caja
            // volvería con la clave de prueba y lo que se escriba se sumaría a ese valor.
            if (IsPostBack) txtPassword.Attributes.Remove("value");

            if (!IsPostBack)
            {
#if DEBUG
                // Solo en compilación Debug: agiliza las pruebas con el usuario del estudiante
                txtLogin.Text = "Erick.Costa";
                txtPassword.Attributes.Add("value", "12345678");
#endif
                if (Request.QueryString["registrado"] == "1")
                {
                    MostrarMensaje("Cuenta creada. Ya puedes iniciar sesión.", "alert alert-success d-block");
                }
            }
        }

        protected void BtnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text;
            if (login == string.Empty || password == string.Empty)
            {
                MostrarMensaje("Ingrese su usuario y contraseña.", null);
                return;
            }

            // La presentación solo conoce a la BLL; la BLL aplica el hash y llama a la DAL
            DataTable dtUser = new BLL.PoliMusicV3.User(strConnString).AuthenticateUser(login, password);
            if (dtUser.Rows.Count == 0)
            {
                MostrarMensaje("Usuario o contraseña incorrectos.", null);
                return;
            }

            DataRow row = dtUser.Rows[0];
            EntityLayer.PoliMusicV3.User user = new EntityLayer.PoliMusicV3.User();
            user.ID = Convert.ToInt32(row["ID_USER"]);
            user.UserName = row["USERNAME"].ToString();
            user.Email = row["EMAIL"].ToString();
            user.Birthday = row["BIRTHDAY"] == DBNull.Value ? string.Empty : Convert.ToDateTime(row["BIRTHDAY"]).ToString("yyyy-MM-dd");
            user.Photo = row["USER_PHOTO"].ToString();
            user.UserType = Convert.ToInt32(row["USER_TYPE"]);

            if (user.UserType != Constants.ID_USER_NORMAL && user.UserType != Constants.ID_USER_ADMIN)
            {
                MostrarMensaje("El usuario no tiene un rol válido.", null);
                return;
            }

            // Ambos roles entran a Default; la página Song muestra el CRUD solo al administrador.
            // (La guía enviaba al admin a DesktopAdmin.aspx, página que no existe en el proyecto.)
            Session[Constants.USER] = user;
            FormsAuthentication.RedirectFromLoginPage(user.UserName, false);
        }

        private void MostrarMensaje(string texto, string css)
        {
            lblMessage.Text = Server.HtmlEncode(texto);
            if (css != null) lblMessage.CssClass = css;
            lblMessage.Visible = true;
        }
    }
}
