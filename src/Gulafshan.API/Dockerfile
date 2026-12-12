# Production image. Build context: src/ papkasi
#   docker build -f src/Gulafshan.API/Dockerfile src

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080
USER $APP_UID

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
# Avval faqat csproj fayllar: restore qatlami kod o'zgarganda keshdan olinadi
COPY ["BuildingBlocks/Gulafshan.Core/Gulafshan.Core.csproj", "BuildingBlocks/Gulafshan.Core/"]
COPY ["BuildingBlocks/Gulafshan.Paging/Gulafshan.Paging.csproj", "BuildingBlocks/Gulafshan.Paging/"]
COPY ["BuildingBlocks/Gulafshan.Paging.AutoMapper/Gulafshan.Paging.AutoMapper.csproj", "BuildingBlocks/Gulafshan.Paging.AutoMapper/"]
COPY ["Gulafshan.Domain/Gulafshan.Domain.csproj", "Gulafshan.Domain/"]
COPY ["Gulafshan.Application/Gulafshan.Application.csproj", "Gulafshan.Application/"]
COPY ["Gulafshan.Infrastructure/Gulafshan.Infrastructure.csproj", "Gulafshan.Infrastructure/"]
COPY ["Gulafshan.API/Gulafshan.API.csproj", "Gulafshan.API/"]
RUN dotnet restore "Gulafshan.API/Gulafshan.API.csproj"
COPY . .
RUN dotnet publish "Gulafshan.API/Gulafshan.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish --no-restore /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Gulafshan.API.dll"]
