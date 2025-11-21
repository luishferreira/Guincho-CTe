FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/CTe.Api/CTe.Api.csproj", "src/CTe.Api/"]
COPY ["src/CTe.Application/CTe.Application.csproj", "src/CTe.Application/"]
COPY ["src/CTe.Domain/CTe.Domain.csproj", "src/CTe.Domain/"]
COPY ["src/CTe.Infrastructure/CTe.Infrastructure.csproj", "src/CTe.Infrastructure/"]
RUN dotnet restore "./src/CTe.Api/CTe.Api.csproj"
COPY . .
WORKDIR "/src/src/CTe.Api"
RUN dotnet build "./CTe.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./CTe.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "CTe.Api.dll"]