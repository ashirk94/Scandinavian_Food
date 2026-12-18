FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["Scandinavian_Food/Scandinavian_Food.csproj", "Scandinavian_Food/"]
RUN dotnet restore "Scandinavian_Food/Scandinavian_Food.csproj"
COPY . .
WORKDIR "/src/Scandinavian_Food"
RUN dotnet publish "Scandinavian_Food.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
# Demo mode by default in the container; override with -e DemoMode__Enabled=false -e Admin__Password=...
ENV DemoMode__Enabled=true
ENTRYPOINT ["dotnet", "Scandinavian_Food.dll"]
