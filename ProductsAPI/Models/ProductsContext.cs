using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ProductsAPI.Models
{
    public class ProductsContext : IdentityDbContext<AppUser,AppRole,int>
    {
        public ProductsContext(DbContextOptions<ProductsContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            modelBuilder.Entity<Product>().HasData(
                new Product { ProductId = 1, ProductName = "Iphone 14", Price = 10.99m, IsActive = false },
                new Product { ProductId = 2, ProductName = "Iphone 15", Price = 20.99m, IsActive = false },
                new Product { ProductId = 3, ProductName = "Iphone 16", Price = 30.99m, IsActive = true },
                new Product { ProductId = 4, ProductName = "Iphone 17", Price = 40.99m, IsActive = true },
                new Product { ProductId = 5, ProductName = "Iphone 18", Price = 50.99m, IsActive = true }
            );
        }

        public DbSet<Product> Product { get; set; }
    }
}
