FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8083

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["Services/Retail/Retail.Presentation/Retail.Presentation.csproj", "Services/Retail/Retail.Presentation/"]
COPY ["Services/Retail/Retail.Infrastructure/Retail.Infrastructure.csproj", "Services/Retail/Retail.Infrastructure/"]
COPY ["Services/Retail/Retail.Application/Retail.Application.csproj", "Services/Retail/Retail.Application/"]
COPY ["Services/Retail/Retail.Domain/Retail.Domain.csproj", "Services/Retail/Retail.Domain/"]
COPY ["BuildingBlocks/BuildingBlocks.csproj", "BuildingBlocks/"]
RUN dotnet restore "Services/Retail/Retail.Presentation/Retail.Presentation.csproj"
COPY . .
WORKDIR "/src/Services/Retail/Retail.Presentation"
RUN dotnet build "Retail.Presentation.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Retail.Presentation.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Retail.Presentation.dll"]
