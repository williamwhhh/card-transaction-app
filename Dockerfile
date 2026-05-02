FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["NuGet.Config", "./"]
COPY ["CardApi.slnx", "./"]
COPY ["src/CardApi/CardApi.csproj", "src/CardApi/"]
COPY ["src/CardApi.Application/CardApi.Application.csproj", "src/CardApi.Application/"]
COPY ["src/CardApi.Domain/CardApi.Domain.csproj", "src/CardApi.Domain/"]
COPY ["src/CardApi.Infrastructure/CardApi.Infrastructure.csproj", "src/CardApi.Infrastructure/"]

RUN dotnet restore "src/CardApi/CardApi.csproj" --configfile NuGet.Config

COPY . .
RUN dotnet publish "src/CardApi/CardApi.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Development

COPY --from=build /app/publish .

EXPOSE 8080

ENTRYPOINT ["dotnet", "CardApi.dll"]
