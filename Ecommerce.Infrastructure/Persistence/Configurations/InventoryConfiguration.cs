using Ecommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ecommerce.Infrastructure.Persistence.Configurations
{
    internal class InventoryConfiguration : IEntityTypeConfiguration<Inventory>
    {
        public void Configure(EntityTypeBuilder<Inventory> builder)
        {
            builder.HasKey(i => i.Id);

            builder.Property(i => i.QuantityAvailable).IsRequired();
            builder.ToTable("Inventories", TB =>
            {
                TB.HasCheckConstraint("CK_Inventory_QuantityAvailable", "[QuantityAvailable] >= 0");
            });

            builder.Property(i => i.ProductId).IsRequired();
            builder.HasIndex(i => i.ProductId).IsUnique();

        }
    }
}
