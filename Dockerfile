# Stage 1: Build & Publish (.NET 10 SDK)
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["WebBanHang.csproj", "./"]
RUN dotnet restore "WebBanHang.csproj"

COPY . .
RUN dotnet publish "WebBanHang.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 2: Runtime (.NET 10 ASP.NET Core)
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

RUN mkdir -p /app/data /app/wwwroot/images

COPY --from=build /app/publish .

ENV DOTNET_RUNNING_IN_CONTAINER=true \
    DatabaseProvider=Sqlite \
    ConnectionStrings__SqliteConnection="Data Source=/app/data/WebBanHang.db" \
    Seed__EnableDemoAccounts=true

EXPOSE 8080

ENTRYPOINT ["sh", "-c", "ASPNETCORE_URLS=http://+:${PORT:-8080} exec dotnet WebBanHang.dll"]
