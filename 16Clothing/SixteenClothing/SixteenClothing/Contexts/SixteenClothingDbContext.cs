using Microsoft.EntityFrameworkCore;
using SixteenClothing.Models;

namespace SixteenClothing.Contexts
{
    public class SixteenClothingDbContext : DbContext
    {
        public SixteenClothingDbContext(DbContextOptions<SixteenClothingDbContext> options)
            : base(options)
        {
        }
        public DbSet<Product> Products { get; set; }
    }
}
