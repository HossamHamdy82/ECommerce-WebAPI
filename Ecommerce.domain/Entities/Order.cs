using ECommerce.Domain.Entities;

namespace Ecommerce.Domain.Entities
{
    public class Order
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalPrice => OrderItems.Sum(item => item.Quantity * item.UnitPrice); // After any modification after making order (only pending orders)
                                                                                             // [ NewTotal = OldTotal + (NewQuantity-OldQuantity)\times UnitPrice]
        private readonly List<OrderItem> _orderItems = new();

        public IReadOnlyCollection<OrderItem> OrderItems => _orderItems.AsReadOnly();

        public OrderStatus Status { get; private set; } = OrderStatus.Pending;

        public void ChangeItemQuantity(int orderItemId, int newQuantity)
        {
            if (Status != OrderStatus.Pending)
                throw new InvalidOperationException("Only pending orders can be modified.");

            if (newQuantity <= 0)
                throw new ArgumentException("Quantity must be greater than zero.");

            var item = OrderItems.FirstOrDefault(x => x.Id == orderItemId);

            if (item is null)
                throw new InvalidOperationException("Order item was not found.");

            item.ChangeQuantity(newQuantity);
        }
        public void Confirm()
        {
            if (Status != OrderStatus.Pending)
                throw new InvalidOperationException("Only pending orders can be confirmed.");

            if (OrderItems.Count <= 0)
                throw new InvalidOperationException("The order should contain at least one item");

            if(OrderItems.Any(i => i.Quantity <= 0))
                throw new InvalidOperationException("All order items must have a positive quantity.");

            Status = OrderStatus.Confirmed;
        } 

        public void AddItem(OrderItem item)
        {
            if (Status != OrderStatus.Pending)
                throw new InvalidOperationException("Only pending orders can be modified.");

            ArgumentNullException.ThrowIfNull(item);

            if (_orderItems.Contains(item)) // Here Contains is better that Any() because it also check that items equality in comparison
                throw new InvalidOperationException("This order item has already been added.");

            _orderItems.Add(item);
        }

        public void RemoveItem(int itemId)
        {
            if (Status != OrderStatus.Pending)
                throw new InvalidOperationException("Only pending orders can be modified.");

            var item = _orderItems.FirstOrDefault(i => i.Id == itemId);

            if (item is null)
                throw new InvalidOperationException("Item not found.");

            _orderItems.Remove(item);
        }
    }
}
