namespace NetStarter.Order.Application.DTOs;

public record CreateOrderRequest
{
    public string? ShippingAddress { get; init; }
    public List<CreateOrderItemRequest> Items { get; init; } = [];
}
