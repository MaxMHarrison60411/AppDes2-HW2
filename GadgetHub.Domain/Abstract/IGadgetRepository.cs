using System.Linq;
using GadgetHub.Domain.Entities;

namespace GadgetHub.Domain.Abstract
{
    /// <summary>
    /// Defines the contract for gadget data access operations.
    /// </summary>
    public interface IGadgetRepository
    {
        /// <summary>
        /// Returns a queryable collection of all gadgets.
        /// </summary>
        IQueryable<Gadget> Gadgets { get; }
    }
}
