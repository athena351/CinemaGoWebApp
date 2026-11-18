using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace CinemaGoEF.Infrastructure.Data;

public class CinemaGoDbContextFactory : IDesignTimeDbContextFactory<CinemaGoDbContext>
{
    public CinemaGoDbContext CreateDbContext(string[] args)
    {
        DbContextOptionsBuilder<CinemaGoDbContext> optionsBuilder =
            new DbContextOptionsBuilder<CinemaGoDbContext>();

        optionsBuilder.UseSqlServer("Server=localhost,1433;Database=CinemaGoApp;User Id=sa;Password=MyStrongPassword123!;TrustServerCertificate=True;");

        return new CinemaGoDbContext(optionsBuilder.Options);
    }
}