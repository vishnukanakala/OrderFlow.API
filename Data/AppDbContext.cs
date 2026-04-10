using Microsoft.EntityFrameworkCore;
using OrderFlow.API.Models;

namespace OrderFlow.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // Each DbSet maps to a table in the database
        public DbSet<Category>  Categories  { get; set; }
        public DbSet<Catalog>   Catalogs    { get; set; }
        public DbSet<Product>   Products    { get; set; }
        public DbSet<Order>     Orders      { get; set; }
        public DbSet<OrderItem> OrderItems  { get; set; }
    }
}
