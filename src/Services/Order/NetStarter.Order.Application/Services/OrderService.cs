using MassTransit;
using Microsoft.EntityFrameworkCore;
using NetStarter.FeatureFlags.Interfaces;
using NetStarter.Messaging.Events;
using NetStarter.Order.Application.DTOs;
using NetStarter.Order.Domain.Entities;
using NetStarter.Shared.Exceptions;
using NetStarter.Shared.Interfaces;
using NetStarter.Shared.Models;

using NetStarter.Order.Application.Interfaces;

namespace NetStarter.Order.Application.Services;

public class OrderService : IOrderService
{
    private readonly IRepository<OrderEntity> _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPublishEndpoint _publishEndpoint;
    private readonly IFeatureFlagService _featureFlagService;

    public OrderService(
        IRepository<OrderEntity> repository,
        IUnitOfWork unitOfWork,
        IPublishEndpoint publishEndpoint,
        IFeatureFlagService featureFlagService)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _publishEndpoint = publishEndpoint;
        _featureFlagService = featureFlagService;
    }

    public async Task<Result<PaginatedResult<OrderDto>>> GetUserOrdersAsync(Guid userId, PaginationQuery query)
    {
        var queryable = _repository.Query().Where(o => o.UserId == userId);
        var totalCount = await queryable.CountAsync();
        var items = await queryable
            .OrderByDescending(o => o.CreatedAt)
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync();

        return Result<PaginatedResult<OrderDto>>.Success(new PaginatedResult<OrderDto>
        {
            Items = items.Select(MapToDto),
            PageNumber = query.PageNumber,
            PageSize = query.PageSize,
            TotalCount = totalCount
        });
    }

    public async Task<Result<OrderDto>> GetByIdAsync(Guid id)
    {
        var order = await _repository.GetByIdAsync(id);
        if (order == null) throw new NotFoundException("Order", id);
        return Result<OrderDto>.Success(MapToDto(order));
    }

    public async Task<Result<OrderDto>> CreateAsync(Guid userId, CreateOrderRequest request)
    {
        var order = new OrderEntity
        {
            UserId = userId,
            ShippingAddress = request.ShippingAddress,
            Items = request.Items.Select(i => new OrderItem
            {
                ProductId = i.ProductId,
                ProductName = i.ProductName,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice
            }).ToList(),
            TotalAmount = request.Items.Sum(i => i.Quantity * i.UnitPrice)
        };

        await _repository.AddAsync(order);
        await _unitOfWork.SaveChangesAsync();

        // Publish event if enabled
        if (await _featureFlagService.IsEnabledAsync("enable-order-events"))
        {
            await _publishEndpoint.Publish(new OrderCreatedEvent
            {
                OrderId = order.Id,
                UserId = userId,
                TotalAmount = order.TotalAmount,
                CreatedAt = order.CreatedAt
            });
        }

        return Result<OrderDto>.Success(MapToDto(order), 201);
    }

    public async Task<Result<OrderDto>> UpdateStatusAsync(Guid id, string status)
    {
        var order = await _repository.GetByIdAsync(id);
        if (order == null) throw new NotFoundException("Order", id);

        var oldStatus = order.Status;
        order.Status = status;
        _repository.Update(order);
        await _unitOfWork.SaveChangesAsync();

        if (await _featureFlagService.IsEnabledAsync("enable-order-events"))
        {
            await _publishEndpoint.Publish(new OrderStatusChangedEvent
            {
                OrderId = order.Id,
                UserId = order.UserId,
                OldStatus = oldStatus,
                NewStatus = status,
                ChangedAt = DateTime.UtcNow
            });
        }

        return Result<OrderDto>.Success(MapToDto(order));
    }

    private static OrderDto MapToDto(OrderEntity o) => new()
    {
        Id = o.Id,
        UserId = o.UserId,
        Status = o.Status,
        TotalAmount = o.TotalAmount,
        ShippingAddress = o.ShippingAddress,
        CreatedAt = o.CreatedAt,
        Items = o.Items.Select(i => new OrderItemDto
        {
            ProductId = i.ProductId,
            ProductName = i.ProductName,
            Quantity = i.Quantity,
            UnitPrice = i.UnitPrice,
            TotalPrice = i.TotalPrice
        }).ToList()
    };
}
