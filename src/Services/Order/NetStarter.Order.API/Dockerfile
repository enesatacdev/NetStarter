FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["src/Services/Order/NetStarter.Order.API/NetStarter.Order.API.csproj", "src/Services/Order/NetStarter.Order.API/"]
COPY ["src/Services/Order/NetStarter.Order.Application/NetStarter.Order.Application.csproj", "src/Services/Order/NetStarter.Order.Application/"]
COPY ["src/Services/Order/NetStarter.Order.Domain/NetStarter.Order.Domain.csproj", "src/Services/Order/NetStarter.Order.Domain/"]
COPY ["src/Services/Order/NetStarter.Order.Infrastructure/NetStarter.Order.Infrastructure.csproj", "src/Services/Order/NetStarter.Order.Infrastructure/"]
COPY ["src/BuildingBlocks/NetStarter.Shared/NetStarter.Shared.csproj", "src/BuildingBlocks/NetStarter.Shared/"]
COPY ["src/BuildingBlocks/NetStarter.Messaging/NetStarter.Messaging.csproj", "src/BuildingBlocks/NetStarter.Messaging/"]
COPY ["src/BuildingBlocks/NetStarter.Logging/NetStarter.Logging.csproj", "src/BuildingBlocks/NetStarter.Logging/"]
COPY ["src/BuildingBlocks/NetStarter.FeatureFlags/NetStarter.FeatureFlags.csproj", "src/BuildingBlocks/NetStarter.FeatureFlags/"]
COPY ["src/BuildingBlocks/NetStarter.RateLimiting/NetStarter.RateLimiting.csproj", "src/BuildingBlocks/NetStarter.RateLimiting/"]
RUN dotnet restore "src/Services/Order/NetStarter.Order.API/NetStarter.Order.API.csproj"
COPY . .
WORKDIR "/src/src/Services/Order/NetStarter.Order.API"
RUN dotnet build -c Release -o /app/build
RUN dotnet publish -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "NetStarter.Order.API.dll"]
