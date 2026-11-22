using System;
using System.Web.UI;
using EntityLayer.PoliMusicV3.Util;

namespace WebAppPoliMusicV3
{
    public partial class SiteMaster : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Datos del usuario en la barra; el control de acceso lo hace PaginaProtegida
            EntityLayer.PoliMusicV3.User usuario = Session[Constants.USER] as EntityLayer.PoliMusicV3.User;
            if (usuario == null)
            {
                imgFoto.Visible = false;
                lblRol.Visible = false;
                return;
            }
            bool esAdmin = usuario.UserType == Constants.ID_USER_ADMIN;
            litUsuario.Text = Server.HtmlEncode(usuario.UserName);
            lblRol.Text = esAdmin ? "Administrador" : "Usuario";
            lblRol.CssClass = esAdmin ? "badge rol-admin" : "badge rol-usuario";
            imgFoto.ImageUrl = string.IsNullOrEmpty(usuario.Photo) ? "~/UserImages/default.jpg" : usuario.Photo;
        }
    }
}
