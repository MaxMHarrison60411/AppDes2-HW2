using System.Linq;
using GadgetHub.Domain.Abstract;
using GadgetHub.Domain.Entities;

namespace GadgetHub.Domain.Concrete
{
    /// <summary>
    /// Concrete implementation of IGadgetRepository that retrieves
    /// gadget data from SQL Server via Entity Framework.
    /// </summary>
    public class EFGadgetRepository : IGadgetRepository
    {
        private readonly EFDbContext _context = new EFDbContext();

        /// <summary>
        /// Returns all gadgets from the database as an IQueryable,
        /// allowing the caller to compose further LINQ queries.
        /// </summary>
        public IQueryable<Gadget> Gadgets
        {
            get { return _context.Gadgets; }
        }
    }
}
