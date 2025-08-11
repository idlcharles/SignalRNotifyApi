using Microsoft.EntityFrameworkCore;
using SignalRNotifyApi.Identity;

namespace SignalRNotifyApi.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) => this.options = options;
        private readonly DbContextOptions<ApplicationDbContext> options;

        public DbContextOptions<ApplicationDbContext> GetOptions()
        {
            return options;
        }

        // public DbSet<OutroModelo>? Itens { get; set; }
    }
}
