using Microsoft.EntityFrameworkCore;
using EFCorePlayground.Models;
using System;
using System.IO;

namespace EFCorePlayground.Data;

/// <summary>
/// Main DbContext showcasing various EF Core features
/// </summary>
public class AppDbContext : DbContext
{
    public DbSet<Customer> Customers { get; set; } = null!;
    public DbSet<Order> Orders { get; set; } = null!;
    public DbSet<Product> Products { get; set; } = null!;
    public DbSet<Category> Categories { get; set; } = null!;
    public DbSet<CustomerAddress> CustomerAddresses { get; set; } = null!;
    public DbSet<OrderItem> OrderItems { get; set; } = null!;
    public DbSet<ProductCategory> ProductCategories { get; set; } = null!;

    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            var dbPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "EFCorePlayground",
                "efcore_playground.db");

            var directory = Path.GetDirectoryName(dbPath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            optionsBuilder
                .UseSqlite($"Data Source={dbPath}")
                .EnableSensitiveDataLogging()
                .EnableDetailedErrors()
                .LogTo(message => System.Diagnostics.Debug.WriteLine(message));
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure Customer entity
        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.Name).IsRequired();
            
            // One-to-One relationship with CustomerAddress
            entity.HasOne(e => e.Address)
                .WithOne(e => e.Customer)
                .HasForeignKey<CustomerAddress>(e => e.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);
            
            // One-to-Many relationship with Orders
            entity.HasMany(e => e.Orders)
                .WithOne(e => e.Customer)
                .HasForeignKey(e => e.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure Order entity
        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.OrderNumber).IsUnique();
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(18,2)");
            
            entity.HasMany(e => e.OrderItems)
                .WithOne(e => e.Order)
                .HasForeignKey(e => e.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure Product entity
        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.SKU).IsUnique();
            entity.Property(e => e.Price).HasColumnType("decimal(18,2)");
            entity.Property(e => e.Name).IsRequired();
        });

        // Configure OrderItem entity
        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(18,2)");
            entity.Property(e => e.Discount).HasColumnType("decimal(18,2)");
            
            entity.HasOne(e => e.Product)
                .WithMany(e => e.OrderItems)
                .HasForeignKey(e => e.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Configure Category entity
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired();
        });

        // Configure ProductCategory (Many-to-Many join table)
        modelBuilder.Entity<ProductCategory>(entity =>
        {
            entity.HasKey(e => new { e.ProductId, e.CategoryId });
            
            entity.HasOne(e => e.Product)
                .WithMany(e => e.ProductCategories)
                .HasForeignKey(e => e.ProductId)
                .OnDelete(DeleteBehavior.Cascade);
            
            entity.HasOne(e => e.Category)
                .WithMany(e => e.ProductCategories)
                .HasForeignKey(e => e.CategoryId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure CustomerAddress entity
        modelBuilder.Entity<CustomerAddress>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.CustomerId).IsUnique();
        });

        // Seed initial data
        SeedData(modelBuilder);
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        // Seed Categories
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Electronics", Description = "Electronic devices and accessories" },
            new Category { Id = 2, Name = "Clothing", Description = "Apparel and fashion items" },
            new Category { Id = 3, Name = "Books", Description = "Books and publications" },
            new Category { Id = 4, Name = "Home & Garden", Description = "Home improvement and gardening" },
            new Category { Id = 5, Name = "Sports", Description = "Sports equipment and accessories" }
        );

        // Seed Products
        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "Laptop Pro", Description = "High-performance laptop", Price = 1299.99m, StockQuantity = 50, SKU = "LAP-001", IsActive = true },
            new Product { Id = 2, Name = "Wireless Mouse", Description = "Ergonomic wireless mouse", Price = 29.99m, StockQuantity = 200, SKU = "MOU-001", IsActive = true },
            new Product { Id = 3, Name = "Mechanical Keyboard", Description = "RGB mechanical keyboard", Price = 129.99m, StockQuantity = 100, SKU = "KEY-001", IsActive = true },
            new Product { Id = 4, Name = "T-Shirt Blue", Description = "Cotton t-shirt", Price = 19.99m, StockQuantity = 500, SKU = "TSH-001", IsActive = true },
            new Product { Id = 5, Name = "Programming Book", Description = "Advanced programming guide", Price = 49.99m, StockQuantity = 150, SKU = "BOK-001", IsActive = true }
        );

        // Seed ProductCategories
        modelBuilder.Entity<ProductCategory>().HasData(
            new ProductCategory { ProductId = 1, CategoryId = 1 },
            new ProductCategory { ProductId = 2, CategoryId = 1 },
            new ProductCategory { ProductId = 3, CategoryId = 1 },
            new ProductCategory { ProductId = 4, CategoryId = 2 },
            new ProductCategory { ProductId = 5, CategoryId = 3 }
        );

        // Seed Customers
        modelBuilder.Entity<Customer>().HasData(
            new Customer { Id = 1, Name = "John Doe", Email = "john@example.com", Phone = "555-0101", CreatedDate = DateTime.Now.AddDays(-30), IsActive = true },
            new Customer { Id = 2, Name = "Jane Smith", Email = "jane@example.com", Phone = "555-0102", CreatedDate = DateTime.Now.AddDays(-25), IsActive = true },
            new Customer { Id = 3, Name = "Bob Johnson", Email = "bob@example.com", Phone = "555-0103", CreatedDate = DateTime.Now.AddDays(-20), IsActive = true }
        );

        // Seed CustomerAddresses
        modelBuilder.Entity<CustomerAddress>().HasData(
            new CustomerAddress { Id = 1, CustomerId = 1, Street = "123 Main St", City = "New York", State = "NY", ZipCode = "10001", Country = "USA" },
            new CustomerAddress { Id = 2, CustomerId = 2, Street = "456 Oak Ave", City = "Los Angeles", State = "CA", ZipCode = "90001", Country = "USA" },
            new CustomerAddress { Id = 3, CustomerId = 3, Street = "789 Pine Rd", City = "Chicago", State = "IL", ZipCode = "60601", Country = "USA" }
        );
    }
}
