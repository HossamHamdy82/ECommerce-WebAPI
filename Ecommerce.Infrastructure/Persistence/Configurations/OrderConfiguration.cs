using Ecommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ecommerce.Infrastructure.Persistence.Configurations
{
    internal class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.HasKey(o => o.Id);
            builder.ToTable("Orders");

            builder.Property(o => o.OrderDate).IsRequired();

            builder.Ignore(o => o.TotalPrice);

            builder.Property(o => o.Status).IsRequired().HasConversion<string>();

            builder.Navigation(x => x.OrderItems).HasField("_orderItems")
                   .UsePropertyAccessMode(PropertyAccessMode.Field); //This tells EF Core to use the backing field (_orderItems)
                                                                     //rather than the public property when accessing the navigation.   

        }
    }
}
