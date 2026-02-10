using NetStarter.Shared.Entities;

namespace NetStarter.Order.Domain.Entities;

public class OrderEntity : BaseEntity
{
    public Guid UserId { get; set; }
    public string Status { get; set; } = "Pending";
    public decimal TotalAmount { get; set; }
    public string? ShippingAddress { get; set; }
    public List<OrderItem> Items { get; set; } = [];
}
