FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY LudeLingo/LudeLingo.csproj LudeLingo/
RUN dotnet restore LudeLingo/LudeLingo.csproj
COPY . .
RUN dotnet build LudeLingo/LudeLingo.csproj -c Release

FROM build AS publish
RUN dotnet publish LudeLingo/LudeLingo.csproj -c Release -o /app/publish --no-build

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "LudeLingo.dll"]