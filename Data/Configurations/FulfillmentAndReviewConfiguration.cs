using AgriConnect.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgriConnect.Api.Data.Configurations;

public class FulfillmentAndReviewConfiguration :
    IEntityTypeConfiguration<Payment>,
    IEntityTypeConfiguration<Shipment>,
    IEntityTypeConfiguration<Review>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.HasKey(x => x.PaymentId);
        builder.Property(x => x.Amount).HasPrecision(12, 2);
        builder.Property(x => x.TransactionReference).HasMaxLength(100);

        builder.HasOne(x => x.Order)
            .WithMany(x => x.Payments)
            .HasForeignKey(x => x.OrderId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    public void Configure(EntityTypeBuilder<Shipment> builder)
    {
        builder.HasKey(x => x.ShipmentId);
        builder.HasIndex(x => x.OrderId).IsUnique();
        builder.Property(x => x.TrackingNumber).HasMaxLength(100);
        builder.Property(x => x.CarrierName).HasMaxLength(100);

        builder.HasOne(x => x.Order)
            .WithOne(x => x.Shipment)
            .HasForeignKey<Shipment>(x => x.OrderId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    public void Configure(EntityTypeBuilder<Review> builder)
    {
        builder.HasKey(x => x.ReviewId);
        builder.HasIndex(x => x.OrderItemId).IsUnique();
        builder.Property(x => x.ConsumerId).HasMaxLength(450).IsRequired();
        builder.Property(x => x.Comment).HasMaxLength(1000);
        builder.Property(x => x.IsVisible).HasDefaultValue(true);

        builder.HasOne(x => x.OrderItem)
            .WithOne(x => x.Review)
            .HasForeignKey<Review>(x => x.OrderItemId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Product)
            .WithMany(x => x.Reviews)
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Consumer)
            .WithMany()
            .HasForeignKey(x => x.ConsumerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
