using AgriConnect.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AgriConnect.Data
{
    /// <summary>
    /// Shared Entity Framework Core database context for AgriConnect.
    /// Merge Member 3's DbSets and OnModelCreating configurations here when integrating.
    /// </summary>
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Member 2 DbSet (stubbed here for compilation)
        public DbSet<Product> Products => Set<Product>();

        // Member 3: Cart & Wishlist DbSets
        public DbSet<Cart> Carts => Set<Cart>();
        public DbSet<CartItem> CartItems => Set<CartItem>();
        public DbSet<Wishlist> Wishlists => Set<Wishlist>();
        public DbSet<WishlistItem> WishlistItems => Set<WishlistItem>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Cart configuration
            builder.Entity<Cart>(entity =>
            {
                entity.HasKey(c => c.CartId);

                entity.HasIndex(c => c.ConsumerId)
                    .IsUnique();

                entity.HasOne(c => c.Consumer)
                    .WithMany()
                    .HasForeignKey(c => c.ConsumerId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(c => c.Items)
                    .WithOne(ci => ci.Cart)
                    .HasForeignKey(ci => ci.CartId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // CartItem configuration
            builder.Entity<CartItem>(entity =>
            {
                entity.HasKey(ci => ci.CartItemId);

                entity.Property(ci => ci.Quantity)
                    .HasPrecision(10, 2);

                entity.HasIndex(ci => new { ci.CartId, ci.ProductId })
                    .IsUnique();

                entity.HasOne(ci => ci.Product)
                    .WithMany()
                    .HasForeignKey(ci => ci.ProductId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Wishlist configuration
            builder.Entity<Wishlist>(entity =>
            {
                entity.HasKey(w => w.WishlistId);

                entity.HasIndex(w => w.ConsumerId)
                    .IsUnique();

                entity.HasOne(w => w.Consumer)
                    .WithMany()
                    .HasForeignKey(w => w.ConsumerId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(w => w.Items)
                    .WithOne(wi => wi.Wishlist)
                    .HasForeignKey(wi => wi.WishlistId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // WishlistItem configuration
            builder.Entity<WishlistItem>(entity =>
            {
                entity.HasKey(wi => wi.WishlistItemId);

                entity.HasIndex(wi => new { wi.WishlistId, wi.ProductId })
                    .IsUnique();

                entity.HasOne(wi => wi.Product)
                    .WithMany()
                    .HasForeignKey(wi => wi.ProductId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
