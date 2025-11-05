using Microsoft.EntityFrameworkCore;

namespace ToTestSqlServerWithAspNetCore;

public class DataContext : DbContext
{
    public DataContext(DbContextOptions<DataContext> options) : base(options)
    {
        Database.Migrate();
    }

    public DbSet<Product> Products { get; set; }
}
