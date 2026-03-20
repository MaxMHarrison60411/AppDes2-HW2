using System.Data.Entity;
using GadgetHub.Domain.Entities;

namespace GadgetHub.Domain.Concrete
{
    /// <summary>
    /// Entity Framework DbContext that maps the Gadget entity
    /// to the Gadgets table in the SQL Server database.
    /// The connection string name "GadgetHubDb" must exist in Web.config.
    /// </summary>
    public class EFDbContext : DbContext
    {
        public EFDbContext() : base("name=GadgetHubDb")
        {
        }

        public DbSet<Gadget> Gadgets { get; set; }
    }
}
