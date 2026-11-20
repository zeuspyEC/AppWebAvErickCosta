using System;
using System.Configuration;
using System.Data;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebAppPoliMusicV2
{
    public partial class Login : Page
    {
        private readonly string strConnString = ConfigurationManager.ConnectionStrings["BDD_PoliMusicConnectionString"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            // Los Attributes se guardan en ViewState: sin esto, tras un intento fallido la
            // caja volvería con "12345678" y lo que se escriba se sumaría a ese valor.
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
                    lblMessage.CssClass = "exito";
                    lblMessage.Text = "Cuenta creada. Ya puedes iniciar sesión.";
                }
            }
        }

        protected void BtnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text;
            if (login == string.Empty || password == string.Empty)
            {
                lblMessage.Text = "Ingrese su usuario y contraseña.";
                return;
            }

            // La capa de negocio aplica el hash SHA1 antes de consultar la base
            DataTable dtUser = new BLL.User(strConnString).AuthenticateUser(login, password);
            if (dtUser.Rows.Count == 0)
            {
                lblMessage.Text = "Usuario o contraseña incorrectos.";
                return;
            }

            DataRow row = dtUser.Rows[0];
            Entities.User user = new Entities.User();
            user.ID = Convert.ToInt32(row["ID_USER"]);
            user.UserName = row["USERNAME"].ToString();
            user.Email = row["EMAIL"].ToString();
            user.Birthday = row["BIRTHDAY"] == DBNull.Value ? string.Empty : Convert.ToDateTime(row["BIRTHDAY"]).ToString("yyyy-MM-dd");
            user.Photo = row["USER_PHOTO"].ToString();
            user.UserType = Convert.ToInt32(row["USER_TYPE"]);

            if (user.UserType != Util.Constants.ID_USER_NORMAL && user.UserType != Util.Constants.ID_USER_ADMIN)
            {
                lblMessage.Text = "El usuario no tiene un rol válido.";
                return;
            }

            // Ambos roles van a Song.aspx; la página muestra u oculta el CRUD según el rol.
            // (La guía enviaba al admin a DesktopAdmin.aspx, página que no existe.)
            Session[Util.Constants.USER] = user;
            FormsAuthentication.RedirectFromLoginPage(user.UserName, false);
        }
    }
}
