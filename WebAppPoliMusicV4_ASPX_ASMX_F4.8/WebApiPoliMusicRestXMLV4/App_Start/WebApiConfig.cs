using System.Web.Http;

namespace WebApiPoliMusicRestXMLV4
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            config.MapHttpAttributeRoutes();

            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );

            // XML queda como formato por defecto; JSON se entrega si el cliente lo pide en Accept
            var json = config.Formatters.JsonFormatter;
            config.Formatters.Remove(json);
            config.Formatters.Add(json);

            // XmlSerializer produce <ArrayOfSong> y <Song> sin el espacio de nombres del proyecto
            config.Formatters.XmlFormatter.UseXmlSerializer = true;
            config.Formatters.XmlFormatter.Indent = true;
        }
    }
}
