using Microsoft.EntityFrameworkCore;

namespace WebApplication1.Models
{
    public class Mydbcontext : DbContext
    {
        public Mydbcontext(DbContextOptions o)  : base(o)
        {
            
        }

        public DbSet<UsersModel> Users { get; set; }
        public DbSet<ProductsModel> Products { get; set; }
        public DbSet<CatagoriesModel> Catagories { get; set; }
    }
}