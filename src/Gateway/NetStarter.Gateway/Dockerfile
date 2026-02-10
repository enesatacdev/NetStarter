FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["src/Gateway/NetStarter.Gateway/NetStarter.Gateway.csproj", "src/Gateway/NetStarter.Gateway/"]
COPY ["src/BuildingBlocks/NetStarter.Shared/NetStarter.Shared.csproj", "src/BuildingBlocks/NetStarter.Shared/"]
COPY ["src/BuildingBlocks/NetStarter.Logging/NetStarter.Logging.csproj", "src/BuildingBlocks/NetStarter.Logging/"]
COPY ["src/BuildingBlocks/NetStarter.RateLimiting/NetStarter.RateLimiting.csproj", "src/BuildingBlocks/NetStarter.RateLimiting/"]
RUN dotnet restore "src/Gateway/NetStarter.Gateway/NetStarter.Gateway.csproj"
COPY . .
WORKDIR "/src/src/Gateway/NetStarter.Gateway"
RUN dotnet build -c Release -o /app/build
RUN dotnet publish -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "NetStarter.Gateway.dll"]
