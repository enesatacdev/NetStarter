using NetStarter.Logging.Extensions;
using NetStarter.RateLimiting.Extensions;
using NetStarter.Shared.Middleware;
using Ocelot.DependencyInjection;
using Ocelot.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.AddSerilogWithElasticsearch();

builder.Configuration.AddJsonFile("ocelot.json", optional: false, reloadOnChange: true);
builder.Services.AddOcelot();

builder.Services.AddNetStarterRateLimiting(builder.Configuration);

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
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
app.UseCors();
app.UseNetStarterRateLimiting();
app.UseWebSockets();
app.MapHealthChecks("/health");

await app.UseOcelot();

app.Run();
