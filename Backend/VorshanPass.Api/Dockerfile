FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
RUN apt-get update && apt-get install -y curl --no-install-recommends && rm -rf /var/lib/apt/lists/*
USER $APP_UID
WORKDIR /app
EXPOSE 5000

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

COPY VorshanPass.sln .
COPY VorshanPass.Domain/VorshanPass.Domain.csproj VorshanPass.Domain/
COPY VorshanPass.Application/VorshanPass.Application.csproj VorshanPass.Application/
COPY VorshanPass.Infrastructure/VorshanPass.Infrastructure.csproj VorshanPass.Infrastructure/
COPY VorshanPass.Api/VorshanPass.Api.csproj VorshanPass.Api/
COPY VorshanPass.Tests/VorshanPass.Tests.csproj VorshanPass.Tests/
RUN dotnet restore VorshanPass.sln

COPY . .

RUN dotnet test VorshanPass.Tests/VorshanPass.Tests.csproj -c $BUILD_CONFIGURATION --verbosity normal

RUN dotnet publish VorshanPass.Api/VorshanPass.Api.csproj -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "VorshanPass.Api.dll"]