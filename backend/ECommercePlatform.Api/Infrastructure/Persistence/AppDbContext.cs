
using ECommercePlatform.Api.Features.Categories;
using ECommercePlatform.Api.Features.Carts;
using ECommercePlatform.Api.Features.Orders;
using ECommercePlatform.Api.Features.Products;
using ECommercePlatform.Api.Features.Users;
using Microsoft.EntityFrameworkCore;

namespace ECommercePlatform.Api.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Category> Categories => Set<Category>();

    public DbSet<Product> Products => Set<Product>();

    public DbSet<User> Users => Set<User>();

    public DbSet<Cart> Carts => Set<Cart>();

    public DbSet<CartItem> CartItems => Set<CartItem>();

    public DbSet<Order> Orders => Set<Order>();

    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Category configuration
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(c => c.CategoryId);

            entity.Property(c => c.CategoryName)
                .HasColumnName("Name")
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(c => c.Description)
                .HasMaxLength(500);

            entity.Property(c => c.IsActive)
                .HasDefaultValue(true);

            entity.HasIndex(c => c.CategoryName)
                .IsUnique();
        });

        // Product configuration
        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(p => p.ProductId);

            entity.Property(p => p.ProductName)
                .HasColumnName("Name")
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(p => p.SKU)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasIndex(p => p.SKU)
                .IsUnique();

            entity.Property(p => p.Description)
                .HasMaxLength(500);

            entity.Property(p => p.Price)
                .HasPrecision(18, 2);

            entity.Property(p => p.IsActive)
                .HasDefaultValue(true);

            entity.ToTable(table =>
            {
                table.HasCheckConstraint(
                    "CK_Products_Price",
                    "[Price] > 0");

                table.HasCheckConstraint(
                    "CK_Products_StockQuantity",
                    "[StockQuantity] >= 0");
            });

            entity.HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(user => user.UserId);

            entity.Property(user => user.Name)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(user => user.Email)
                .IsRequired()
                .HasMaxLength(254);

            entity.Property(user => user.NormalizedEmail)
                .IsRequired()
                .HasMaxLength(254);

            entity.HasIndex(user => user.NormalizedEmail)
                .IsUnique();

            entity.Property(user => user.PasswordHash)
                .IsRequired()
                .HasMaxLength(512);

            entity.Property(user => user.Role)
                .IsRequired()
                .HasMaxLength(20)
                .HasDefaultValue(UserRoles.Customer);

            entity.Property(user => user.IsActive)
                .HasDefaultValue(true);

            entity.ToTable(table => table.HasCheckConstraint(
                "CK_Users_Role",
                "[Role] IN (N'Admin', N'Customer')"));
        });

        modelBuilder.Entity<Cart>(entity =>
        {
            entity.HasKey(cart => cart.CartId);

            entity.Property(cart => cart.CreatedAtUtc)
                .IsRequired();

            entity.HasIndex(cart => cart.UserId)
                .IsUnique();

            entity.HasOne<User>()
                .WithOne()
                .HasForeignKey<Cart>(cart => cart.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<CartItem>(entity =>
        {
            entity.HasKey(item => item.CartItemId);

            entity.Property(item => item.Quantity)
                .IsRequired();

            entity.HasIndex(item => new { item.CartId, item.ProductId })
                .IsUnique();

            entity.ToTable(table => table.HasCheckConstraint(
                "CK_CartItems_Quantity",
                "[Quantity] > 0"));

            entity.HasOne(item => item.Cart)
                .WithMany(cart => cart.Items)
                .HasForeignKey(item => item.CartId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(item => item.Product)
                .WithMany()
                .HasForeignKey(item => item.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(order => order.OrderId);

            entity.Property(order => order.Status)
                .HasConversion<string>()
                .IsRequired()
                .HasMaxLength(20)
                .HasDefaultValue(OrderStatus.Placed);

            entity.Property(order => order.TotalAmount)
                .HasPrecision(18, 2)
                .IsRequired();

            entity.Property(order => order.CreatedAtUtc)
                .IsRequired();

            entity.Property(order => order.CancelledAtUtc);

            entity.HasIndex(order => new { order.UserId, order.CreatedAtUtc })
                .IsDescending(false, true);

            entity.ToTable(table =>
            {
                table.HasCheckConstraint("CK_Orders_TotalAmount", "[TotalAmount] > 0");
                table.HasCheckConstraint(
                    "CK_Orders_Status",
                    "[Status] IN (N'Placed', N'Cancelled')");
            });

            entity.HasOne<User>()
                .WithMany()
                .HasForeignKey(order => order.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.HasKey(item => item.OrderItemId);

            entity.Property(item => item.ProductNameAtPurchase)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(item => item.Quantity)
                .IsRequired();

            entity.Property(item => item.UnitPriceAtPurchase)
                .HasPrecision(18, 2)
                .IsRequired();

            entity.ToTable(table =>
            {
                table.HasCheckConstraint("CK_OrderItems_Quantity", "[Quantity] > 0");
                table.HasCheckConstraint("CK_OrderItems_UnitPrice", "[UnitPriceAtPurchase] > 0");
            });

            entity.HasOne(item => item.Order)
                .WithMany(order => order.Items)
                .HasForeignKey(item => item.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne<Product>()
                .WithMany()
                .HasForeignKey(item => item.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
