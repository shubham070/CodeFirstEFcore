FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# copy csproj and restore
COPY CodeFirstEFCore.csproj ./
RUN dotnet restore CodeFirstEFCore.csproj

# copy everything else and publish
COPY . ./
RUN dotnet publish CodeFirstEFCore.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/runtime:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish ./
COPY appsettings.json ./

ENV DOTNET_RUNNING_IN_CONTAINER=true
ENV ASPNETCORE_URLS=http://+:80

# Set connection string via environment variable for SQL Server in container
# Example: docker run -e "ConnectionStrings__DefaultConnection=Server=db;Database=CodeFirstEfCoreDb;User Id=sa;Password=YourPassword123;MultipleActiveResultSets=true;TrustServerCertificate=True" myimage

ENTRYPOINT ["dotnet", "CodeFirstEFCore.dll"]
