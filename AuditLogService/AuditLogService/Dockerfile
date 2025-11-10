FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

COPY ["AuditLogService/AuditLogService/AuditLogService.csproj", "AuditLogService/"]
COPY ["AuditLogService/AuditLogService.Domain/AuditLogService.Domain.csproj", "AuditLogService.Domain/"]
COPY ["AuditLogService/AuditLogService.Infrastructure/AuditLogService.Infrastructure.csproj", "AuditLogService.Infrastructure/"]
COPY ["AuditLogService/AuditLogService.Service/AuditLogService.Service.csproj", "AuditLogService.Service/"]
COPY ["AuditLogService/AuditLogService.Shared/AuditLogService.Shared.csproj", "AuditLogService.Shared/"]

RUN dotnet restore "AuditLogService/AuditLogService.csproj"
COPY . .
WORKDIR "/src/AuditLogService"
RUN dotnet build "AuditLogService.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "AuditLogService.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "AuditLogService.dll"]