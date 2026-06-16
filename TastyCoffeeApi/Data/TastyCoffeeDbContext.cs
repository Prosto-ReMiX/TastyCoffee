using Microsoft.EntityFrameworkCore;
using TastyCoffeeApi.Models;

namespace TastyCoffeeApi.Data;

public class TastyCoffeeDbContext : DbContext
{
    public TastyCoffeeDbContext(DbContextOptions<TastyCoffeeDbContext> options)
        : base(options)
    {
    }

    public DbSet<Category> Categories => Set<Category>();

    public DbSet<Product> Products => Set<Product>();

    public DbSet<ProductVariant> ProductVariants => Set<ProductVariant>();

    public DbSet<PackageFormat> PackageFormats => Set<PackageFormat>();

    public DbSet<PackageUnit> PackageUnits => Set<PackageUnit>();

    public DbSet<Image> Images => Set<Image>();

    public DbSet<Favorite> Favorites => Set<Favorite>();

    public DbSet<CartItem> CartItems => Set<CartItem>();

    public DbSet<Order> Orders => Set<Order>();

    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    public DbSet<User> Users => Set<User>();

    public DbSet<GuestSession> GuestSessions => Set<GuestSession>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Category>(entity =>
        {
            entity.ToTable("Categories");
            entity.Property(x => x.Name).HasMaxLength(255).IsRequired();
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("Products");
            entity.Property(x => x.Name).HasMaxLength(255).IsRequired();
            entity.Property(x => x.Characteristics).HasColumnType("longtext").IsRequired();
            entity.HasOne(x => x.Category)
                .WithMany(x => x.Products)
                .HasForeignKey(x => x.CategoryId);
        });

        modelBuilder.Entity<ProductVariant>(entity =>
        {
            entity.ToTable("ProductVariants");
            entity.Property(x => x.Price).HasPrecision(10, 2);
            entity.HasOne(x => x.Product)
                .WithMany(x => x.Variants)
                .HasForeignKey(x => x.ProductId);
            entity.HasOne(x => x.PackageFormat)
                .WithMany(x => x.ProductVariants)
                .HasForeignKey(x => x.PackageFormatId);
            entity.HasIndex(x => x.ProductId);
            entity.HasIndex(x => x.PackageFormatId);
        });

        modelBuilder.Entity<PackageFormat>(entity =>
        {
            entity.ToTable("PackageFormats");
            entity.Property(x => x.Name).HasMaxLength(255).IsRequired();
            entity.Property(x => x.DisplayName).HasMaxLength(255).IsRequired();
            entity.HasIndex(x => x.Name).IsUnique();
            entity.HasOne(x => x.PackageUnit)
                .WithMany(x => x.PackageFormats)
                .HasForeignKey(x => x.PackageUnitId);
        });

        modelBuilder.Entity<PackageUnit>(entity =>
        {
            entity.ToTable("PackageUnits");
            entity.Property(x => x.Name).HasMaxLength(255).IsRequired();
            entity.Property(x => x.DisplayName).HasMaxLength(255).IsRequired();
            entity.HasIndex(x => x.Name).IsUnique();
        });

        modelBuilder.Entity<Image>(entity =>
        {
            entity.ToTable("Images");
            entity.Property(x => x.ImagePath).HasMaxLength(500).IsRequired();
            entity.HasIndex(x => new { x.ProductId, x.PackageFormatId, x.ImagePath, x.ImageType })
                .IsUnique();
            entity.HasOne(x => x.Product)
                .WithMany(x => x.Images)
                .HasForeignKey(x => x.ProductId);
            entity.HasOne(x => x.PackageFormat)
                .WithMany()
                .HasForeignKey(x => x.PackageFormatId);
        });

        modelBuilder.Entity<Favorite>(entity =>
        {
            entity.ToTable("Favorites");
            entity.HasIndex(x => new { x.OwnerType, x.OwnerId, x.ProductId })
                .IsUnique();
            entity.HasOne(x => x.Product)
                .WithMany()
                .HasForeignKey(x => x.ProductId);
        });

        modelBuilder.Entity<CartItem>(entity =>
        {
            entity.ToTable("CartItems");
            entity.HasIndex(x => new { x.OwnerType, x.OwnerId, x.VariantId })
                .IsUnique();
            entity.HasOne(x => x.Variant)
                .WithMany()
                .HasForeignKey(x => x.VariantId);
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.ToTable("Orders");
            entity.Property(x => x.Status).HasMaxLength(64).IsRequired();
            entity.Property(x => x.TotalPrice).HasPrecision(10, 2);
            entity.HasIndex(x => new { x.OwnerType, x.OwnerId });
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.ToTable("OrderItems");
            entity.Property(x => x.Price).HasPrecision(10, 2);
            entity.HasOne(x => x.Order)
                .WithMany(x => x.Items)
                .HasForeignKey(x => x.OrderId);
            entity.HasOne(x => x.Variant)
                .WithMany()
                .HasForeignKey(x => x.VariantId);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("Users");
            entity.Property(x => x.FirstName).HasMaxLength(255);
            entity.Property(x => x.LastName).HasMaxLength(255);
            entity.Property(x => x.Role).HasMaxLength(64);
            entity.Property(x => x.Phone).HasMaxLength(64);
            entity.Property(x => x.Email).HasMaxLength(255);
            entity.Property(x => x.Address).HasMaxLength(500);
            entity.Property(x => x.Password).HasMaxLength(255);
            entity.HasIndex(x => x.Email).IsUnique();
        });

        modelBuilder.Entity<GuestSession>(entity =>
        {
            entity.ToTable("GuestSessions");
            entity.Property(x => x.SessionKey).HasMaxLength(64).IsRequired();
            entity.HasIndex(x => x.SessionKey).IsUnique();
        });
    }
}
