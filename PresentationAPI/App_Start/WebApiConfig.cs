using System.Web.Http;
using System.Web.Http.Cors;

namespace Inventory_Tracker_API
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            // ✅ Enable CORS globally (so frontend like React/Angular can access the API)
            var cors = new EnableCorsAttribute("*", "*", "*");
            config.EnableCors(cors);

            // ✅ Use attribute routing (for [RoutePrefix] and [Route] in controllers)
            config.MapHttpAttributeRoutes();

            // ✅ Default route (fallback)
            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );

        }
    }
}
