using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace Ecommerce.Infrastructure.Persistence.Configurations
{
    internal class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
    {
        public void Configure(EntityTypeBuilder<OrderItem> builder)
        {
            builder.HasKey(i => i.Id);
            builder.ToTable("OrderItems");

            builder.Property(i => i.UnitPrice).IsRequired().HasPrecision(18, 2);

            builder.Property(i => i.Quantity).IsRequired();

            builder.ToTable(TB =>
            {
                TB.HasCheckConstraint("CK_OrderItems_Quantity", "[Quantity] > 0");
            });

            builder.HasIndex(i => i.OrderId);// EF Core conventionally creates indexes for foreign keys,
                                             // Explicit configuration is useful when you want to make the intended indexing clear.

            builder.HasIndex(i => i.ProductId);

            builder.HasOne(i => i.Product).WithMany(i => i.OrderItems)
                   .HasForeignKey(i => i.ProductId).IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(i => i.Order).WithMany(i => i.OrderItems)
                   .HasForeignKey(i => i.OrderId).IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);

            builder.Navigation(i => i.Order)
                   .IsRequired(); //EF Core can map a read-only navigation property backed by a private field,
                                  //but we should explicitly configure the backing field so there is no ambiguity.
        }
    }
}
