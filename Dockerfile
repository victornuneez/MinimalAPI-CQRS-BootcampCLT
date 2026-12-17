FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["src/MinimalAPI.Domain/MinimalAPI.Domain.csproj", "src/MinimalAPI.Domain/"]

COPY ["src/MinimalAPI.Application/MinimalAPI.Application.csproj", "src/MinimalAPI.Application/"]

COPY ["src/MinimalAPI.Infrastructure/MinimalAPI.Infrastructure.csproj", "src/MinimalAPI.Infrastructure/"]

COPY ["src/MinimalAPI.Presentation/MinimalAPI.Presentation.csproj", "src/MinimalAPI.Presentation/"]

RUN dotnet restore "src/MinimalAPI.Presentation/MinimalAPI.Presentation.csproj"

COPY . .

RUN dotnet publish "src/MinimalAPI.Presentation/MinimalAPI.Presentation.csproj" \
    --configuration Release \
    --output /app/publish \
    --no-restore \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

ENV ASPNETCORE_HTTP_PORTS=9090
EXPOSE 9090

COPY --from=build /app/publish .

USER $APP_UID

ENTRYPOINT ["dotnet", "MinimalAPI.Presentation.dll"]