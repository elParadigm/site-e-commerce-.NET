using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using site_e_commerce.Models;

namespace site_e_commerce.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
    {
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();
        public DbSet<PiggyBank> PiggyBanks => Set<PiggyBank>();
        public DbSet<Contribution> Contributions => Set<Contribution>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Product>()
                .HasOne(product => product.Category)
                .WithMany(category => category.Products)
                .HasForeignKey(product => product.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Order>()
                .HasIndex(order => order.OrderNumber)
                .IsUnique();

            builder.Entity<OrderItem>()
                .HasOne(item => item.Order)
                .WithMany(order => order.Items)
                .HasForeignKey(item => item.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<PiggyBank>()
                .HasOne(piggyBank => piggyBank.Product)
                .WithMany()
                .HasForeignKey(piggyBank => piggyBank.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<PiggyBank>()
                .HasIndex(piggyBank => piggyBank.ShareCode)
                .IsUnique();

            builder.Entity<Contribution>()
                .HasOne(contribution => contribution.PiggyBank)
                .WithMany(piggyBank => piggyBank.Contributions)
                .HasForeignKey(contribution => contribution.PiggyBankId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Computers" },
                new Category { Id = 2, Name = "Phones" },
                new Category { Id = 3, Name = "Accessories" });

            builder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Student Laptop", Description = "A reliable laptop for studying, development, and everyday work.", Price = 899.99m, StockQuantity = 12, Popularity = 95, CategoryId = 1, ImageUrl = "https://placehold.co/600x400?text=Student+Laptop" },
                new Product { Id = 2, Name = "Mechanical Keyboard", Description = "A comfortable mechanical keyboard with a precise typing experience.", Price = 79.90m, StockQuantity = 35, Popularity = 80, CategoryId = 3, ImageUrl = "https://placehold.co/600x400?text=Keyboard" },
                new Product { Id = 3, Name = "Wireless Mouse", Description = "An ergonomic wireless mouse for work and study.", Price = 29.90m, StockQuantity = 50, Popularity = 75, CategoryId = 3, ImageUrl = "https://placehold.co/600x400?text=Mouse" },
                new Product { Id = 4, Name = "Smartphone Pro", Description = "A modern smartphone with a bright display and excellent battery life.", Price = 649.00m, StockQuantity = 18, Popularity = 98, CategoryId = 2, ImageUrl = "https://placehold.co/600x400?text=Smartphone" },
                new Product { Id = 5, Name = "USB-C Hub", Description = "Expand your laptop with HDMI, USB, and card-reader ports.", Price = 39.99m, StockQuantity = 27, Popularity = 70, CategoryId = 3, ImageUrl = "https://placehold.co/600x400?text=USB-C+Hub" },
                new Product { Id = 6, Name = "Noise Cancelling Headphones", Description = "Focus on your work with comfortable active noise cancellation.", Price = 129.50m, StockQuantity = 20, Popularity = 88, CategoryId = 3, ImageUrl = "https://placehold.co/600x400?text=Headphones" });
        }
    }
}
