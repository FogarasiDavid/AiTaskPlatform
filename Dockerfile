FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["AiTaskPlatform.Api/AiTaskPlatform.Api.csproj", "AiTaskPlatform.Api/"]
COPY ["AiTaskPlatform.Application/AiTaskPlatform.Application.csproj", "AiTaskPlatform.Application/"]
COPY ["AiTaskPlatform.Domain/AiTaskPlatform.Domain.csproj", "AiTaskPlatform.Domain/"]
COPY ["AiTaskPlatform.Infrastructure/AiTaskPlatform.Infrastructure.csproj", "AiTaskPlatform.Infrastructure/"]

RUN dotnet restore "AiTaskPlatform.Api/AiTaskPlatform.Api.csproj"

COPY . .
WORKDIR "/src/AiTaskPlatform.Api"
RUN dotnet build "AiTaskPlatform.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "AiTaskPlatform.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

USER app

COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "AiTaskPlatform.Api.dll"]