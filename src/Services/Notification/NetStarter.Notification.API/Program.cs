using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using NetStarter.FeatureFlags.Extensions;
using NetStarter.Logging.Extensions;
using NetStarter.Messaging.Extensions;
using NetStarter.Notification.API.Consumers;
using NetStarter.Notification.API.Hubs;
using NetStarter.RateLimiting.Extensions;
using NetStarter.Shared.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.AddSerilogWithElasticsearch();

// JWT for SignalR authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
.AddJwtBearer(options =>
{
    var jwtSecret = builder.Configuration["Jwt:Secret"] ?? "NetStarterDefaultSecretKey123456789!";
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true, ValidateAudience = true, ValidateLifetime = true, ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "NetStarter",
        ValidAudience = builder.Configuration["Jwt:Audience"] ?? "NetStarter",
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
        NameClaimType = ClaimTypes.NameIdentifier
    };

    // Allow JWT tokens for SignalR via query string
    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            var accessToken = context.Request.Query["access_token"];
            var path = context.HttpContext.Request.Path;
            if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/notifications-hub"))
            {
                context.Token = accessToken;
            }
            return Task.CompletedTask;
        }
    };
});

// SignalR
builder.Services.AddSignalR();

// MassTransit with consumers
builder.Services.AddMassTransitWithRabbitMq(builder.Configuration, bus =>
{
    bus.AddConsumer<OrderCreatedEventConsumer>();
    bus.AddConsumer<OrderStatusChangedEventConsumer>();
    bus.AddConsumer<UserRegisteredEventConsumer>();
});

builder.Services.AddFeatureFlags(builder.Configuration);
builder.Services.AddNetStarterRateLimiting(builder.Configuration);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "NetStarter Notification API", Version = "v1" });
});

// CORS for SignalR clients
builder.Services.AddCors(options =>
{
    options.AddPolicy("SignalRPolicy", policy =>
    {
        policy.AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials()
              .SetIsOriginAllowed(_ => true);
    });
});

builder.Services.AddHealthChecks();

var app = builder.Build();

app.UseMiddleware<GlobalExceptionMiddleware>();
if (app.Environment.IsDevelopment()) { app.UseSwagger(); app.UseSwaggerUI(); }

app.UseCors("SignalRPolicy");
app.UseAuthentication();
app.UseAuthorization();
app.UseNetStarterRateLimiting();

app.MapHub<NotificationHub>("/notifications-hub");
app.MapControllers();
app.MapHealthChecks("/health");

app.Run();
