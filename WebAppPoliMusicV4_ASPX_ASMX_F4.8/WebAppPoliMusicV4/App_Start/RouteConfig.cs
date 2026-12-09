using System.Web.Routing;
using Microsoft.AspNet.FriendlyUrls;

namespace WebAppPoliMusicV4
{
    public static class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            // Rutas sin extensión: /Song en lugar de /Song.aspx
            routes.EnableFriendlyUrls(new FriendlyUrlSettings { AutoRedirectMode = RedirectMode.Permanent });
        }
    }
}
