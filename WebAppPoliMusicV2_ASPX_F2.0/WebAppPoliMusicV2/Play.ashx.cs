using System.Configuration;
using System.Web;

namespace WebAppPoliMusicV2
{
    /// <summary>
    /// Suma una reproducción a la canción indicada. Lo llama Scripts/song.js con POST
    /// cuando el usuario empieza a escuchar. Al estar bajo la autenticación por
    /// formularios, un usuario sin sesión no puede llamarlo.
    /// </summary>
    public class Play : IHttpHandler
    {
        public bool IsReusable
        {
            get { return true; }
        }

        public void ProcessRequest(HttpContext context)
        {
            int id;
            if (context.Request.HttpMethod != "POST" || !int.TryParse(context.Request.Form["id"], out id))
            {
                context.Response.StatusCode = 400;
                return;
            }
            string cadena = ConfigurationManager.ConnectionStrings["BDD_PoliMusicConnectionString"].ConnectionString;
            int filas = new BLL.Song(cadena).AddPlay(id);
            context.Response.StatusCode = filas > 0 ? 204 : 404;
        }
    }
}
