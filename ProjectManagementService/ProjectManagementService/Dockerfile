FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["ProjectManagementService/ProjectManagementService/ProjectManagementService.csproj", "ProjectManagementService/"]
COPY ["ProjectManagementService/ProjectManagementService.Domain/ProjectManagementService.Domain.csproj", "ProjectManagementService.Domain/"]
COPY ["ProjectManagementService/ProjectManagementService.Infrastructure/ProjectManagementService.Infrastructure.csproj", "ProjectManagementService.Infrastructure/"]
COPY ["ProjectManagementService/ProjectManagementService.Service/ProjectManagementService.Service.csproj", "ProjectManagementService.Service/"]
COPY ["ProjectManagementService/ProjectManagementService.Shared/ProjectManagementService.Shared.csproj", "ProjectManagementService.Shared/"]
COPY ["Shared.Messaging/Shared.Messaging/Shared.Messaging.csproj", "Shared.Messaging/"]

RUN dotnet restore "ProjectManagementService/ProjectManagementService.csproj"
COPY . .
WORKDIR "/src/ProjectManagementService"
RUN dotnet build "ProjectManagementService.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "ProjectManagementService.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ProjectManagementService.dll"]