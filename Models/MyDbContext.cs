using Microsoft.EntityFrameworkCore;
using project_btvn.Models;
namespace project_btvn.Models
{
    public class MyDbContext: DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=localhost;Initial Catalog=project_btvn;Integrated Security=True; TrustServerCertificate=True");
            
        }
        public DbSet<ItemUser> Users { get; set; }
        
        public DbSet<ItemCategory> Categories { get; set; }
        public DbSet<ItemAdv> Adv { get; set; }
        public DbSet<ItemCustomer> Customers { get; set; }
        public DbSet<ItemMenu> Menus { get; set; }
        public DbSet<ItemMenuUser> MenuUser { get; set; }
        public DbSet<ItemNews> News { get; set; }
        public DbSet<ItemProduct> Products { get; set; }
        public DbSet<ItemOrder> Orders { get; set; }
        public DbSet<ItemOrderDetail> OrdersDetail { get; set; }
        public DbSet<ItemRating> Rates { get; set; }
        public DbSet<ItemSlide> Slides { get; set; }
    }
}
