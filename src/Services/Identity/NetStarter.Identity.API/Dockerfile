FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["src/Services/Identity/NetStarter.Identity.API/NetStarter.Identity.API.csproj", "src/Services/Identity/NetStarter.Identity.API/"]
COPY ["src/Services/Identity/NetStarter.Identity.Application/NetStarter.Identity.Application.csproj", "src/Services/Identity/NetStarter.Identity.Application/"]
COPY ["src/Services/Identity/NetStarter.Identity.Domain/NetStarter.Identity.Domain.csproj", "src/Services/Identity/NetStarter.Identity.Domain/"]
COPY ["src/Services/Identity/NetStarter.Identity.Infrastructure/NetStarter.Identity.Infrastructure.csproj", "src/Services/Identity/NetStarter.Identity.Infrastructure/"]
COPY ["src/BuildingBlocks/NetStarter.Shared/NetStarter.Shared.csproj", "src/BuildingBlocks/NetStarter.Shared/"]
COPY ["src/BuildingBlocks/NetStarter.Messaging/NetStarter.Messaging.csproj", "src/BuildingBlocks/NetStarter.Messaging/"]
COPY ["src/BuildingBlocks/NetStarter.Logging/NetStarter.Logging.csproj", "src/BuildingBlocks/NetStarter.Logging/"]
COPY ["src/BuildingBlocks/NetStarter.FeatureFlags/NetStarter.FeatureFlags.csproj", "src/BuildingBlocks/NetStarter.FeatureFlags/"]
COPY ["src/BuildingBlocks/NetStarter.RateLimiting/NetStarter.RateLimiting.csproj", "src/BuildingBlocks/NetStarter.RateLimiting/"]
RUN dotnet restore "src/Services/Identity/NetStarter.Identity.API/NetStarter.Identity.API.csproj"
COPY . .
WORKDIR "/src/src/Services/Identity/NetStarter.Identity.API"
RUN dotnet build -c Release -o /app/build
RUN dotnet publish -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "NetStarter.Identity.API.dll"]
