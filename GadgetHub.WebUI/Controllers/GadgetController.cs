using System.Linq;
using System.Web.Mvc;
using GadgetHub.Domain.Abstract;
using GadgetHub.WebUI.Models;

namespace GadgetHub.WebUI.Controllers
{
    public class GadgetController : Controller
    {
        private readonly IGadgetRepository _repository;
        public int PageSize = 4;

        public GadgetController(IGadgetRepository repository)
        {
            _repository = repository;
        }

        /// <summary>
        /// Displays a paginated, optionally category-filtered list of gadgets.
        /// URLs: /           -> all gadgets page 1
        ///       /Page/2     -> all gadgets page 2
        ///       /Smartphones           -> smartphones page 1
        ///       /Smartphones/Page/2    -> smartphones page 2
        /// </summary>
        public ViewResult List(string category = null, int page = 1)
        {
            var gadgets = _repository.Gadgets
                .Where(g => category == null || g.Category == category)
                .OrderBy(g => g.GadgetId);

            var model = new GadgetListViewModel
            {
                Gadgets  = gadgets
                    .Skip((page - 1) * PageSize)
                    .Take(PageSize),

                PagingInfo = new PagingInfo
                {
                    CurrentPage  = page,
                    ItemsPerPage = PageSize,
                    TotalItems   = gadgets.Count()
                },

                CurrentCategory = category
            };

            return View(model);
        }
    }
}
