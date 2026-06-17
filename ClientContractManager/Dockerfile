# Build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY ["ClientContractManager/ClientContractManager.csproj", "ClientContractManager/"]
RUN dotnet restore "ClientContractManager/ClientContractManager.csproj"

COPY . .
WORKDIR "/src/ClientContractManager"
RUN dotnet publish "ClientContractManager.csproj" -c Release -o /app/publish

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 8080

ENTRYPOINT ["dotnet", "ClientContractManager.dll"]