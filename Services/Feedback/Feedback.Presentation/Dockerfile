FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8088

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["Services/Feedback/Feedback.Presentation/Feedback.Presentation.csproj", "Services/Feedback/Feedback.Presentation/"]
COPY ["Services/Feedback/Feedback.Infrastructure/Feedback.Infrastructure.csproj", "Services/Feedback/Feedback.Infrastructure/"]
COPY ["Services/Feedback/Feedback.Application/Feedback.Application.csproj", "Services/Feedback/Feedback.Application/"]
COPY ["Services/Feedback/Feedback.Domain/Feedback.Domain.csproj", "Services/Feedback/Feedback.Domain/"]
COPY ["BuildingBlocks/BuildingBlocks.csproj", "BuildingBlocks/"]
RUN dotnet restore "Services/Feedback/Feedback.Presentation/Feedback.Presentation.csproj"
COPY . .
WORKDIR "/src/Services/Feedback/Feedback.Presentation"
RUN dotnet build "Feedback.Presentation.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Feedback.Presentation.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Feedback.Presentation.dll"]
