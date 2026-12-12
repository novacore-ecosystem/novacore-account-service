# Build from the repository root:
#   docker build -f src/NovaCore.Accounts.DbMigrator/Dockerfile --secret id=nuget_token,env=NUGET_TOKEN .
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /app

COPY ["Directory.Build.props", "Directory.Packages.props", "global.json", "nuget.config", "./"]
COPY ["src/NovaCore.Accounts.Application/NovaCore.Accounts.Application.csproj", "src/NovaCore.Accounts.Application/"]
COPY ["src/NovaCore.Accounts.Domain/NovaCore.Accounts.Domain.csproj", "src/NovaCore.Accounts.Domain/"]
COPY ["src/NovaCore.Accounts.Infrastructure/NovaCore.Accounts.Infrastructure.csproj", "src/NovaCore.Accounts.Infrastructure/"]
COPY ["src/NovaCore.Accounts.Persistence/NovaCore.Accounts.Persistence.csproj", "src/NovaCore.Accounts.Persistence/"]
COPY ["src/NovaCore.Accounts.DbMigrator/NovaCore.Accounts.DbMigrator.csproj", "src/NovaCore.Accounts.DbMigrator/"]

# The feed credential only exists during this step and is never stored in a layer
RUN --mount=type=secret,id=nuget_token     env "NuGetPackageSourceCredentials_github-nova=Username=docker;Password=$(cat /run/secrets/nuget_token)"     dotnet restore "src/NovaCore.Accounts.DbMigrator/NovaCore.Accounts.DbMigrator.csproj"

COPY src/ src/

RUN dotnet publish "src/NovaCore.Accounts.DbMigrator/NovaCore.Accounts.DbMigrator.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

USER $APP_UID

ENTRYPOINT ["dotnet", "NovaCore.Accounts.DbMigrator.dll"]
