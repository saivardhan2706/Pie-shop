using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace WebApplication2.Model
{
    public class VardhanPieShopDbContext:IdentityDbContext
    {
        

        public VardhanPieShopDbContext(DbContextOptions<VardhanPieShopDbContext> options) : base(options)
        { 
        
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Pie> pies { get; set; }

        public DbSet<ShoppingCartItem> shoppingCartItems { get; set; }

        public DbSet<Order> Orders {  get; set; }

        public DbSet<OrderDetail> OrderDetails { get; set; }
    }
}
