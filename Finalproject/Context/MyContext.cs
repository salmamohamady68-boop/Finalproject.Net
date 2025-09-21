using Finalproject.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace Finalproject.Context
{
    public class MyContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string connectionString = "Server=SALMA\\SQLEXPRESS;Database=GEFCoreFinalProjectNet;Trusted_Connection=True;TrustServerCertificate=true";
            optionsBuilder.UseSqlServer(connectionString);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            var users = new List<User>()
            {
               new User { UserId = 1, FirstName = "Ahmed", LastName = "Ali", Email = "ahmed@example.com", Password = "12345" },
               new User { UserId = 2, FirstName = "Sara", LastName = "Mohamed", Email = "sara@example.com", Password = "54321" },
               new User { UserId = 3, FirstName = "Omar", LastName = "Hassan", Email = "omar@example.com", Password = "67890" },
               new User { UserId = 4, FirstName = "Laila", LastName = "Khaled", Email = "laila@example.com", Password = "98765" },
               new User { UserId = 5, FirstName = "Mona", LastName = "Said", Email = "mona@example.com", Password = "11223" }
            };

            // ✅ Seed Categories
            var categories = new List<Category>()
            {
                new Category { CategoryId = 1, Name = "Electronics", Description = "Electronic devices and gadgets" },
                new Category { CategoryId = 2, Name = "Books", Description = "Books and magazines" },
                new Category { CategoryId = 3, Name = "Clothing", Description = "Men and women clothing" },
                new Category { CategoryId = 4, Name = "Sports", Description = "Sports equipment and accessories" },
                new Category { CategoryId = 5, Name = "Home & Kitchen", Description = "Household items and kitchen tools" }
    };

           
            var products = new List<Product>()
        {
                new Product { ProductId = 1, Title = "Laptop", Price = 15000, Description = "Gaming Laptop", Quantity = 5, ImagePath = "laptop.jpg", CategoryId = 1 },
                new Product { ProductId = 2, Title = "Smartphone", Price = 8000, Description = "Latest smartphone", Quantity = 10, ImagePath = "phone.jpg", CategoryId = 1 },
                new Product { ProductId = 3, Title = "Headphones", Price = 600, Description = "Wireless headphones", Quantity = 20, ImagePath = "headphones.jpg", CategoryId = 1 },
                new Product { ProductId = 4, Title = "C# Programming", Price = 250, Description = "Learn C# step by step", Quantity = 20, ImagePath = "csharp.jpg", CategoryId = 2 },
                new Product { ProductId = 5, Title = "T-shirt", Price = 150, Description = "Cotton T-shirt", Quantity = 50, ImagePath = "tshirt.jpg", CategoryId = 3 },
                new Product { ProductId = 6, Title = "Jeans", Price = 400, Description = "Blue jeans", Quantity = 30, ImagePath = "jeans.jpg", CategoryId = 3 },
                new Product { ProductId = 7, Title = "Football", Price = 200, Description = "Official size football", Quantity = 15, ImagePath = "football.jpg", CategoryId = 4 },
                new Product { ProductId = 8, Title = "Basketball Shoes", Price = 1200, Description = "Comfortable basketball shoes", Quantity = 8, ImagePath = "shoes.jpg", CategoryId = 4 },
                new Product { ProductId = 9, Title = "Blender", Price = 800, Description = "Kitchen blender", Quantity = 12, ImagePath = "blender.jpg", CategoryId = 5 },
                new Product { ProductId = 10, Title = "Cookware Set", Price = 1500, Description = "Non-stick cookware set", Quantity = 10, ImagePath = "cookware.jpg", CategoryId = 5 }
    };

           
            modelBuilder.Entity<User>().HasData(users);
            modelBuilder.Entity<Category>().HasData(categories);
            modelBuilder.Entity<Product>().HasData(products);

            base.OnModelCreating(modelBuilder);
        }

        #region Tables
        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<Product> Products { get; set; }
        public virtual DbSet<Category> Categories { get; set; }
        #endregion
    }
}
