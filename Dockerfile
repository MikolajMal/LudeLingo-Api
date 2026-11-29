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

#docker run -d --name ludelingo-db -p 1433:1433 -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=TwojeSilneHaslo123!" mcr.microsoft.com/mssql/server:2022-latest
#docker run --name ludelingo-api --network ludelingo-network -p 5175:8080 -e "ConnectionStrings__LudeLingoDbConnectionString=Server=ludelingo-db,1433;Database=LudeLingoDb;User Id=sa;Password=TwojeSilneHaslo123!;TrustServerCertificate=True;" ludelingo-api:latest

#https://www.youtube.com/watch?v=cWMztQwIQNs

#docker run -d --name ludelingo-db --network ludelingo-network -p 1433:1433 -v ludelingo-db-volume:/var/opt/mssql -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=TwojeSilneHaslo123!" mcr.microsoft.com/mssql/server:2022-latest