using System.Web.Mvc;
using System.Web.Routing;
using Ninject;
using GadgetHub.WebUI.App_Start;
using GadgetHub.WebUI.Infrastructure;

namespace GadgetHub.WebUI
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();

            var kernel = new StandardKernel();
            DependencyResolver.SetResolver(new NinjectDependencyResolver(kernel));

            RouteConfig.RegisterRoutes(RouteTable.Routes);
        }
    }
}