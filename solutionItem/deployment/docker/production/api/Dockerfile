# =========================================================
# Build Arguments
# =========================================================
ARG SDK_IMAGE=mcr.microsoft.com/dotnet/sdk:10.0
ARG RUNTIME_IMAGE=mcr.microsoft.com/dotnet/aspnet:10.0

# =========================================================
# Build Stage
# =========================================================
FROM ${SDK_IMAGE} AS build

ARG BUILD_CONFIGURATION=Release
ARG ASPNETCORE_ENVIRONMENT=Production

WORKDIR /src

RUN if [ -z "$ASPNETCORE_ENVIRONMENT" ]; then \
        echo "Error: ASPNETCORE_ENVIRONMENT is not set"; \
        exit 1; \
    fi

# =========================================================
# Project files
# =========================================================

# Host
COPY ["src/Hosts/Api/Janus.Api/Janus.Api.csproj", "src/Hosts/Api/Janus.Api/"]

# Common Host
COPY ["src/Common/Common.Presentation/Common.Presentation.csproj", "src/Common/Common.Presentation/"]

# Application Layer
COPY ["src/Application/Janus.Application/Janus.Application.csproj", "src/Application/Janus.Application/"]
COPY ["src/Application/Janus.Application.Contracts/Janus.Application.Contracts.csproj", "src/Application/Janus.Application.Contracts/"]

# Domain Layer
COPY ["src/Domain/Janus.Domain/Janus.Domain.csproj", "src/Domain/Janus.Domain/"]

# Infrastructure Layer
COPY ["src/Infrastructure/Janus.Infrastructure/Janus.Infrastructure.csproj", "src/Infrastructure/Janus.Infrastructure/"]
COPY ["src/Infrastructure/Janus.Infrastructure.Acl/Janus.Infrastructure.Acl.csproj", "src/Infrastructure/Janus.Infrastructure.Acl/"]
COPY ["src/Infrastructure/Janus.Infrastructure.Persistence.EF/Janus.Infrastructure.Persistence.EF.csproj", "src/Infrastructure/Janus.Infrastructure.Persistence.EF/"]

# Common Layer
COPY ["src/Common/Common.Application/Common.Application.csproj", "src/Common/Common.Application/"]
COPY ["src/Common/Common.Domain/Common.Domain.csproj", "src/Common/Common.Domain/"]
COPY ["src/Common/Common.Framework/Common.Framework.csproj", "src/Common/Common.Framework/"]
COPY ["src/Common/Infrastructure/Common.Infrastructure/Common.Infrastructure.csproj", "src/Common/Infrastructure/Common.Infrastructure/"]
COPY ["src/Common/Infrastructure/Common.Infrastructure.Persistence/Common.Infrastructure.Persistence.csproj", "src/Common/Infrastructure/Common.Infrastructure.Persistence/"]
COPY ["src/Common/Infrastructure/Common.Infrastructure.Persistence.EF/Common.Infrastructure.Persistence.EF.csproj", "src/Common/Infrastructure/Common.Infrastructure.Persistence.EF/"]

# Framework Layer
COPY ["src/Framework/Janus.Framework/Janus.Framework.csproj", "src/Framework/Janus.Framework/"]


# =========================================================
# NuGet configuration
# =========================================================
COPY nuget.${ASPNETCORE_ENVIRONMENT}.config ./nuget.config

# =========================================================
# Restore
# =========================================================
RUN dotnet restore \
    src/Hosts/Api/Janus.Api/Janus.Api.csproj \
    --configfile ./nuget.config

# =========================================================
# Source
# =========================================================
COPY src/ ./src/

WORKDIR /src/src/Hosts/Api/Janus.Api

# =========================================================
# Build
# =========================================================
RUN dotnet build Janus.Api.csproj \
    -c ${BUILD_CONFIGURATION} \
    --no-restore

# =========================================================
# Publish
# =========================================================
RUN dotnet publish Janus.Api.csproj \
    -c ${BUILD_CONFIGURATION} \
    --no-build \
    --no-restore \
    -o /app/publish \
    /p:UseAppHost=false

# =========================================================
# Runtime Stage
# =========================================================
FROM ${RUNTIME_IMAGE} AS final

ARG ASPNETCORE_ENVIRONMENT=Production

WORKDIR /app

# =========================================================
# Runtime environment
# =========================================================
ENV TZ=Asia/Tehran
ENV ASPNETCORE_ENVIRONMENT=${ASPNETCORE_ENVIRONMENT}

# =========================================================
# Ports
# =========================================================
EXPOSE 80
EXPOSE 443

# =========================================================
# Application
# =========================================================
COPY --from=build /app/publish .

# =========================================================
# Never run as root
# =========================================================
USER $APP_UID

# =========================================================
# Application entrypoint
# =========================================================
ENTRYPOINT ["dotnet", "Janus.Api.dll"]
