using Microsoft.EntityFrameworkCore;

namespace FAST.POC.DAL;

public class PocDbContextFactory : BaseDesignTimeContextFactory<PocDbContext>
{
    protected override string? Schema => "dbo";
    protected override PocDbContext CreateDbContext(DbContextOptions<PocDbContext> options)
    {
        return new PocDbContext(options);
    }

}
