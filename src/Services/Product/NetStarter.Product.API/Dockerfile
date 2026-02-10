FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["src/Services/Product/NetStarter.Product.API/NetStarter.Product.API.csproj", "src/Services/Product/NetStarter.Product.API/"]
COPY ["src/Services/Product/NetStarter.Product.Application/NetStarter.Product.Application.csproj", "src/Services/Product/NetStarter.Product.Application/"]
COPY ["src/Services/Product/NetStarter.Product.Domain/NetStarter.Product.Domain.csproj", "src/Services/Product/NetStarter.Product.Domain/"]
COPY ["src/Services/Product/NetStarter.Product.Infrastructure/NetStarter.Product.Infrastructure.csproj", "src/Services/Product/NetStarter.Product.Infrastructure/"]
COPY ["src/BuildingBlocks/NetStarter.Shared/NetStarter.Shared.csproj", "src/BuildingBlocks/NetStarter.Shared/"]
COPY ["src/BuildingBlocks/NetStarter.Logging/NetStarter.Logging.csproj", "src/BuildingBlocks/NetStarter.Logging/"]
COPY ["src/BuildingBlocks/NetStarter.FeatureFlags/NetStarter.FeatureFlags.csproj", "src/BuildingBlocks/NetStarter.FeatureFlags/"]
COPY ["src/BuildingBlocks/NetStarter.RateLimiting/NetStarter.RateLimiting.csproj", "src/BuildingBlocks/NetStarter.RateLimiting/"]
RUN dotnet restore "src/Services/Product/NetStarter.Product.API/NetStarter.Product.API.csproj"
COPY . .
WORKDIR "/src/src/Services/Product/NetStarter.Product.API"
RUN dotnet build -c Release -o /app/build
RUN dotnet publish -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "NetStarter.Product.API.dll"]
