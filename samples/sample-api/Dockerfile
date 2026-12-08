# syntax=docker/dockerfile:1

FROM mcr.microsoft.com/dotnet/sdk:10.0-alpine AS build
WORKDIR /src
COPY Directory.Build.props ./
COPY SimpleApi/SimpleApi.csproj SimpleApi/packages.lock.json SimpleApi/
RUN dotnet restore SimpleApi/SimpleApi.csproj --locked-mode
COPY SimpleApi/ SimpleApi/
RUN dotnet publish SimpleApi/SimpleApi.csproj --configuration Release --no-restore --output /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine AS final
WORKDIR /app
RUN apk upgrade --no-cache
ENV ASPNETCORE_HTTP_PORTS=8080 \
    DOTNET_RUNNING_IN_CONTAINER=true
COPY --from=build /app/publish .
USER 1654:1654
EXPOSE 8080
HEALTHCHECK --interval=30s --timeout=3s --start-period=10s --retries=3 \
  CMD ["sh", "-c", "wget -qO- http://127.0.0.1:8080/health || exit 1"]
ENTRYPOINT ["dotnet", "SimpleApi.dll"]
