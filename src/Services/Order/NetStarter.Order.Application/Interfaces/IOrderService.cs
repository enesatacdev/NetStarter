using NetStarter.Order.Application.DTOs;
using NetStarter.Shared.Models;

namespace NetStarter.Order.Application.Interfaces;

public interface IOrderService
{
    Task<Result<PaginatedResult<OrderDto>>> GetUserOrdersAsync(Guid userId, PaginationQuery query);
    Task<Result<OrderDto>> GetByIdAsync(Guid id);
    Task<Result<OrderDto>> CreateAsync(Guid userId, CreateOrderRequest request);
    Task<Result<OrderDto>> UpdateStatusAsync(Guid id, string status);
}
