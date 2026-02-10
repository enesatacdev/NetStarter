using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Serilog;
using Serilog.Sinks.Elasticsearch;

namespace NetStarter.Logging.Extensions;

public static class SerilogExtensions
{
    public static WebApplicationBuilder AddSerilogWithElasticsearch(this WebApplicationBuilder builder)
    {
        var environment = builder.Environment.EnvironmentName;
        var configuration = builder.Configuration;
        var applicationName = builder.Environment.ApplicationName;

        Log.Logger = new LoggerConfiguration()
            .ReadFrom.Configuration(configuration)
            .Enrich.FromLogContext()
            .Enrich.WithEnvironmentName()
            .Enrich.WithMachineName()
            .Enrich.WithProperty("Application", applicationName)
            .WriteTo.Console()
            .WriteTo.Elasticsearch(new ElasticsearchSinkOptions(
                new Uri(configuration["Elasticsearch:Url"] ?? "http://localhost:9200"))
            {
                AutoRegisterTemplate = true,
                AutoRegisterTemplateVersion = AutoRegisterTemplateVersion.ESv7,
                IndexFormat = $"netstarter-{applicationName.ToLower().Replace(".", "-")}-{environment.ToLower()}-{DateTime.UtcNow:yyyy-MM}",
                NumberOfShards = 1,
                NumberOfReplicas = 0
            })
            .CreateLogger();

        builder.Host.UseSerilog();

        return builder;
    }
}
