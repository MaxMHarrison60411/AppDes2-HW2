using System.Web.Mvc;
using System.Web.Routing;

namespace GadgetHub.WebUI.App_Start
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            // /Smartphones/Page/2
            routes.MapRoute(
                name:        "CategoryPage",
                url:         "{category}/Page/{page}",
                defaults:    new { controller = "Gadget", action = "List" },
                constraints: new { page = @"\d+" }
            );

            // /Smartphones
            routes.MapRoute(
                name:     "Category",
                url:      "{category}",
                defaults: new { controller = "Gadget", action = "List", page = 1 }
            );

            // /Page/2
            routes.MapRoute(
                name:        "Pagination",
                url:         "Page/{page}",
                defaults:    new { controller = "Gadget", action = "List" },
                constraints: new { page = @"\d+" }
            );

            // default
            routes.MapRoute(
                name:     "Default",
                url:      "{controller}/{action}/{id}",
                defaults: new { controller = "Gadget", action = "List", id = UrlParameter.Optional }
            );
        }
    }
}
