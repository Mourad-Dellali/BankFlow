# Build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY ["BankFlow.sln", "./"]
COPY ["Directory.Build.props", "./"]
COPY ["src/BankFlow.Api/BankFlow.Api.csproj", "src/BankFlow.Api/"]
COPY ["src/BankFlow.Application/BankFlow.Application.csproj", "src/BankFlow.Application/"]
COPY ["src/BankFlow.Domain/BankFlow.Domain.csproj", "src/BankFlow.Domain/"]
COPY ["src/BankFlow.Infrastructure/BankFlow.Infrastructure.csproj", "src/BankFlow.Infrastructure/"]

RUN dotnet restore "src/BankFlow.Api/BankFlow.Api.csproj"

COPY . .
RUN dotnet publish "src/BankFlow.Api/BankFlow.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
EXPOSE 8080

ENV ASPNETCORE_URLS=http://+:8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "BankFlow.Api.dll"]
