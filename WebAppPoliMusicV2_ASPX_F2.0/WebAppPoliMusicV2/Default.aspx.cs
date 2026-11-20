using System;
using System.Web.UI;

namespace WebAppPoliMusicV2
{
    public partial class _Default : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Página de inicio: la autenticación por formularios ya garantizó la sesión
            Response.Redirect("~/Song.aspx", false);
        }
    }
}
