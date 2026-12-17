#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:3.1 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:3.1 AS build
WORKDIR /src
COPY ["Scandinavian_Food/Scandinavian_Food.csproj", "Scandinavian_Food/"]
RUN dotnet restore "Scandinavian_Food/Scandinavian_Food.csproj"
COPY . .
WORKDIR "/src/Scandinavian_Food"
RUN dotnet build "Scandinavian_Food.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Scandinavian_Food.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Scandinavian_Food.dll"]