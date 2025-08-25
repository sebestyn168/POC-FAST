using Microsoft.EntityFrameworkCore;

namespace FAST.POC.DAL
{
    public class PocDbContext : DbContext
    {
        public DbSet<FAST.POC.Models.Counter> Counters { get; set; }

        public PocDbContext(DbContextOptions<PocDbContext> options) : base(options)
        { }
    }
}
