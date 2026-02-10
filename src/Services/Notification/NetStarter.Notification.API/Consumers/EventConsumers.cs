using MassTransit;
using Microsoft.AspNetCore.SignalR;
using NetStarter.FeatureFlags.Interfaces;
using NetStarter.Messaging.Events;
using NetStarter.Notification.API.Hubs;

namespace NetStarter.Notification.API.Consumers;

public class OrderCreatedEventConsumer : IConsumer<OrderCreatedEvent>
{
    private readonly IHubContext<NotificationHub> _hubContext;
    private readonly IFeatureFlagService _featureFlagService;
    private readonly ILogger<OrderCreatedEventConsumer> _logger;

    public OrderCreatedEventConsumer(
        IHubContext<NotificationHub> hubContext,
        IFeatureFlagService featureFlagService,
        ILogger<OrderCreatedEventConsumer> logger)
    {
        _hubContext = hubContext;
        _featureFlagService = featureFlagService;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<OrderCreatedEvent> context)
    {
        var evt = context.Message;
        _logger.LogInformation("Received OrderCreatedEvent: OrderId={OrderId}, UserId={UserId}", evt.OrderId, evt.UserId);

        if (!await _featureFlagService.IsEnabledAsync("enable-notifications"))
        {
            _logger.LogInformation("Notifications disabled, skipping");
            return;
        }

        // Notify the user who placed the order
        await _hubContext.Clients.Group($"user-{evt.UserId}").SendAsync("ReceiveNotification", new
        {
            Type = "OrderCreated",
            Message = $"Your order #{evt.OrderId.ToString()[..8]} has been placed successfully!",
            evt.OrderId,
            evt.TotalAmount,
            Timestamp = DateTime.UtcNow
        });

        // Notify admins
        await _hubContext.Clients.Group("admins").SendAsync("ReceiveNotification", new
        {
            Type = "NewOrder",
            Message = $"New order #{evt.OrderId.ToString()[..8]} placed. Amount: {evt.TotalAmount:C}",
            evt.OrderId,
            evt.UserId,
            evt.TotalAmount,
            Timestamp = DateTime.UtcNow
        });
    }
}

public class OrderStatusChangedEventConsumer : IConsumer<OrderStatusChangedEvent>
{
    private readonly IHubContext<NotificationHub> _hubContext;
    private readonly IFeatureFlagService _featureFlagService;
    private readonly ILogger<OrderStatusChangedEventConsumer> _logger;

    public OrderStatusChangedEventConsumer(
        IHubContext<NotificationHub> hubContext,
        IFeatureFlagService featureFlagService,
        ILogger<OrderStatusChangedEventConsumer> logger)
    {
        _hubContext = hubContext;
        _featureFlagService = featureFlagService;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<OrderStatusChangedEvent> context)
    {
        var evt = context.Message;
        _logger.LogInformation("Received OrderStatusChangedEvent: OrderId={OrderId}, {OldStatus} → {NewStatus}",
            evt.OrderId, evt.OldStatus, evt.NewStatus);

        if (!await _featureFlagService.IsEnabledAsync("enable-notifications")) return;

        await _hubContext.Clients.Group($"user-{evt.UserId}").SendAsync("ReceiveOrderUpdate", new
        {
            evt.OrderId,
            evt.OldStatus,
            evt.NewStatus,
            Message = $"Order #{evt.OrderId.ToString()[..8]} status changed: {evt.OldStatus} → {evt.NewStatus}",
            Timestamp = DateTime.UtcNow
        });
    }
}

public class UserRegisteredEventConsumer : IConsumer<UserRegisteredEvent>
{
    private readonly IHubContext<NotificationHub> _hubContext;
    private readonly IFeatureFlagService _featureFlagService;
    private readonly ILogger<UserRegisteredEventConsumer> _logger;

    public UserRegisteredEventConsumer(
        IHubContext<NotificationHub> hubContext,
        IFeatureFlagService featureFlagService,
        ILogger<UserRegisteredEventConsumer> logger)
    {
        _hubContext = hubContext;
        _featureFlagService = featureFlagService;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<UserRegisteredEvent> context)
    {
        var evt = context.Message;
        _logger.LogInformation("Received UserRegisteredEvent: UserId={UserId}, Email={Email}", evt.UserId, evt.Email);

        if (!await _featureFlagService.IsEnabledAsync("enable-notifications")) return;

        await _hubContext.Clients.Group("admins").SendAsync("ReceiveNotification", new
        {
            Type = "NewUser",
            Message = $"New user registered: {evt.FullName} ({evt.Email})",
            evt.UserId,
            evt.Email,
            Timestamp = DateTime.UtcNow
        });
    }
}
