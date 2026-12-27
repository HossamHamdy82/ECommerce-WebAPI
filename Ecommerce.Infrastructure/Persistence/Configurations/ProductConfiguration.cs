using Ecommerce.Domain.Entities;
using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ecommerce.Infrastructure.Persistence.Configurations
{
    internal class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.HasKey(p => p.Id);
            builder.ToTable("Products");

            builder.Property(p => p.Name)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(p => p.Price)
                   .IsRequired()
                   .HasPrecision(18, 2);

            builder.HasIndex(p => p.CategoryId);

            builder.ToTable(TB =>
            {
                TB.HasCheckConstraint("CK_Product_Price", "[Price] >= 0");
            });

            builder.Property(p => p.IsActive).IsRequired();

            builder.HasOne(p => p.Inventory).WithOne(p => p.Product)
                   .HasForeignKey<Inventory>(p => p.ProductId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(p => p.Category)
                  .WithMany(c => c.Products).IsRequired()
                  .HasForeignKey(p => p.CategoryId)
                  .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
