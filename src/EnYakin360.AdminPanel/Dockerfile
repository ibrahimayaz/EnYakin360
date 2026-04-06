FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["src/EnYakin360.AdminPanel/EnYakin360.AdminPanel.csproj", "src/EnYakin360.AdminPanel/"]
COPY ["src/EnYakin360.Application/EnYakin360.Application.csproj", "src/EnYakin360.Application/"]
COPY ["src/EnYakin360.Domain/EnYakin360.Domain.csproj", "src/EnYakin360.Domain/"]
COPY ["src/EnYakin360.Infrastructure/EnYakin360.Infrastructure.csproj", "src/EnYakin360.Infrastructure/"]
COPY ["src/EnYakin360.SharedKernel/EnYakin360.SharedKernel.csproj", "src/EnYakin360.SharedKernel/"]
RUN dotnet restore "src/EnYakin360.AdminPanel/EnYakin360.AdminPanel.csproj"
COPY . .
WORKDIR "/src/src/EnYakin360.AdminPanel"
RUN dotnet publish -c Release -o /app/publish --no-restore

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "EnYakin360.AdminPanel.dll"]
