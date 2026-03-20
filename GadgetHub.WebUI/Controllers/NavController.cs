using System.Linq;
using System.Web.Mvc;
using GadgetHub.Domain.Abstract;

namespace GadgetHub.WebUI.Controllers
{
    /// <summary>
    /// Handles the category navigation menu rendered as a partial view
    /// in the shared layout.
    /// </summary>
    public class NavController : Controller
    {
        private readonly IGadgetRepository _repository;

        public NavController(IGadgetRepository repository)
        {
            _repository = repository;
        }

        /// <summary>
        /// Builds a distinct, sorted list of category names from the
        /// repository and passes the currently selected category so
        /// Menu.cshtml can highlight it.
        /// </summary>
        public PartialViewResult Menu(string category = null)
        {
            ViewBag.SelectedCategory = category;

            var categories = _repository.Gadgets
                .Select(g => g.Category)
                .Distinct()
                .OrderBy(c => c);

            return PartialView(categories);
        }
    }
}
