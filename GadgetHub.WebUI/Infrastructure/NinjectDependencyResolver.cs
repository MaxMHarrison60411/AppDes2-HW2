using System;
using System.Collections.Generic;
using System.Web.Mvc;
using Ninject;
using GadgetHub.Domain.Abstract;
using GadgetHub.Domain.Concrete;

namespace GadgetHub.WebUI.Infrastructure
{
    /// <summary>
    /// Integrates Ninject as the MVC dependency resolver, providing
    /// constructor injection throughout the web application.
    /// </summary>
    public class NinjectDependencyResolver : IDependencyResolver
    {
        private readonly IKernel _kernel;

        public NinjectDependencyResolver(IKernel kernel)
        {
            _kernel = kernel;
            AddBindings();
        }

        // ── IDependencyResolver implementation ────────────────────────────────

        public object GetService(Type serviceType)
        {
            return _kernel.TryGet(serviceType);
        }

        public IEnumerable<object> GetServices(Type serviceType)
        {
            return _kernel.GetAll(serviceType);
        }

        // ── Ninject bindings ──────────────────────────────────────────────────

        /// <summary>
        /// Binds IGadgetRepository to the real EF-backed implementation.
        /// Ninject will instantiate EFGadgetRepository (and its EFDbContext)
        /// whenever a controller requests IGadgetRepository.
        /// </summary>
        private void AddBindings()
        {
            _kernel.Bind<IGadgetRepository>().To<EFGadgetRepository>();
        }
    }
}
