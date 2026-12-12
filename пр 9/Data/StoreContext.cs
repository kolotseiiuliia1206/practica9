using Microsoft.EntityFrameworkCore; 
using np_9.Models;                   

namespace np_9.Data
{

    public class StoreContext : DbContext
    {
        
        public DbSet<Product> Products { get; set; }
        
        public DbSet<Order> Orders { get; set; }
        
        public DbSet<OrderItem> OrderItems { get; set; }

        
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {

            optionsBuilder.UseSqlServer(
                "Server=(localdb)\\MSSQLLocalDB;Database=OnlineStoreDb;Trusted_Connection=True;TrustServerCertificate=True;"
                );

        }

        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            
            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Product)          
                .WithMany()                        
                .HasForeignKey(oi => oi.ProductId) 
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Телефон Xiomi", Price = 50000, ImageUrl = "pack://application:,,,/Images/phone.jpg" },
                new Product { Id = 2, Name = "Ноутбук Honor", Price = 85000, ImageUrl = "pack://application:,,,/Images/laptop.jpg" },
                new Product { Id = 3, Name = "Наушники Rayzer", Price = 12000, ImageUrl = "pack://application:,,,/Images/headphones.jpg" },
                new Product { Id = 4, Name = "Умные часы", Price = 25000, ImageUrl = "pack://application:,,,/Images/watch.jpg" }
            ); // первые товарчики

        }
    }
}