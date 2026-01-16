FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["ServicioPedidos/ServicioPedidos.csproj", "ServicioPedidos/"]
RUN dotnet restore "ServicioPedidos/ServicioPedidos.csproj"
COPY . .
WORKDIR "/src/ServicioPedidos"
RUN dotnet build "ServicioPedidos.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "ServicioPedidos.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ServicioPedidos.dll"]
