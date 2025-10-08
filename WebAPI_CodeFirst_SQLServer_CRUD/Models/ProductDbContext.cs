using Microsoft.EntityFrameworkCore;

namespace WebAPI_CodeFirst_SQLServer_CRUD.Models
{
    public class ProductDbContext:DbContext
    {
        public ProductDbContext(DbContextOptions<ProductDbContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; }
    }
}
