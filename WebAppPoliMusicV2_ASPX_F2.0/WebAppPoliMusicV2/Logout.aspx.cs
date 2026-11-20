using System;
using System.Web.Security;
using System.Web.UI;

namespace WebAppPoliMusicV2
{
    public partial class Logout : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Se cierra la autenticación por formularios y también la sesión;
            // si solo se hiciera SignOut, el usuario seguiría guardado en Session.
            FormsAuthentication.SignOut();
            Session.Abandon();
            Response.Redirect("~/Login.aspx", false);
        }
    }
}
