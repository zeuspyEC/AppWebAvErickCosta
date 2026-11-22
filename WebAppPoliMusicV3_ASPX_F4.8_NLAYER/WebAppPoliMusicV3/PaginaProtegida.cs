using System;
using System.Web.Security;
using System.Web.UI;
using EntityLayer.PoliMusicV3.Util;

namespace WebAppPoliMusicV3
{
    /// <summary>
    /// Base de las páginas que exigen un usuario en sesión (Default, Song, About, Contact).
    /// La autenticación por formularios protege la URL, pero la cookie puede seguir viva
    /// aunque la sesión haya expirado; aquí se cubre ese caso antes de cargar la página.
    /// </summary>
    public class PaginaProtegida : Page
    {
        protected EntityLayer.PoliMusicV3.User Usuario { get; private set; }

        protected bool EsAdmin
        {
            get { return Usuario != null && Usuario.UserType == Constants.ID_USER_ADMIN; }
        }

        protected override void OnInit(EventArgs e)
        {
            Usuario = Session[Constants.USER] as EntityLayer.PoliMusicV3.User;
            if (Usuario == null)
            {
                FormsAuthentication.SignOut();
                // endResponse = true corta el ciclo de vida: la página no llega a ejecutarse
                Response.Redirect(FormsAuthentication.LoginUrl, true);
            }
            base.OnInit(e);
        }
    }
}
