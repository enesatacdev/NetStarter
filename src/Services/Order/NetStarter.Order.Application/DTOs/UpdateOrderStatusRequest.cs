namespace NetStarter.Order.Application.DTOs;

public record UpdateOrderStatusRequest
{
    public string Status { get; init; } = string.Empty;
}
