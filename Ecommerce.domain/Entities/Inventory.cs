using ECommerce.Domain.Entities;

namespace Ecommerce.Domain.Entities
{
    public class Inventory
    {
        public int Id { get; set; }

        public int QuantityAvailable { get; set; }

        public int ProductId { get; set; }

        public Product Product { get; set; } = null!;
    }
}
