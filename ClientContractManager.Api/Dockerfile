# Build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY ["ClientContractManager.Api/ClientContractManager.Api.csproj", "ClientContractManager.Api/"]
RUN dotnet restore "ClientContractManager.Api/ClientContractManager.Api.csproj"

COPY . .
WORKDIR "/src/ClientContractManager.Api"
RUN dotnet publish "ClientContractManager.Api.csproj" -c Release -o /app/publish

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 8080

ENTRYPOINT ["dotnet", "ClientContractManager.Api.dll"]