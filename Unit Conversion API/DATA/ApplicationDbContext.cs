using Microsoft.EntityFrameworkCore;
using Unit_Conversion_API.Models;

namespace Unit_Conversion_API.DATA
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<ConversionCategory> Categories { get; set; }

        public DbSet<Unit> Units { get; set; }
    }
}
