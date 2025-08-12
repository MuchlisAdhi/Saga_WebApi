# Dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["Saga.WebApi/Saga.WebApi.csproj", "WebApi/"]
RUN dotnet restore "Saga.WebApi/Saga.WebApi.csproj"
COPY . .
WORKDIR "/src/Saga.WebApi"
RUN dotnet build "Saga.WebApi.csproj" -c Release -o /app/build
RUN dotnet publish "Saga.WebApi.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Saga.WebApi.dll"]
