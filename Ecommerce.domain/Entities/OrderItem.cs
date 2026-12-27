using Ecommerce.Domain.Entities;

namespace ECommerce.Domain.Entities;

public class OrderItem // Is junction table between order and product
{
    public OrderItem(int quantity, decimal unitPrice)
    {
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero.");

        if (unitPrice < 0)
            throw new ArgumentException("Unit price cannot be negative."); 

        Quantity = quantity;
        UnitPrice = unitPrice;
    }
    public int Id { get; set; }

    public int Quantity { get; private set; }

    public decimal UnitPrice { get; private set; }

    public int OrderId { get; set; }

    public Order Order { get; set; } = null!;

    public int ProductId { get; set; }

    public Product Product { get; set; } = null!;

    public void ChangeQuantity(int newQuantity)
    {
        if (newQuantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero.");

        Quantity = newQuantity;
    }
}