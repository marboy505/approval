# Build stage
FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /app

# Copy csproj and restore dependencies
COPY ["backend/MatrixAuthority.API/MatrixAuthority.API.csproj", "backend/MatrixAuthority.API/"]
WORKDIR /app/backend/MatrixAuthority.API
RUN dotnet restore

# Copy everything else and build
WORKDIR /app
COPY . .
WORKDIR /app/backend/MatrixAuthority.API
RUN dotnet publish -c Release -o out

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:6.0
WORKDIR /app

# Install MySQL connector dependencies
RUN apt-get update && apt-get install -y \
    libmysqlclient-dev \
    && rm -rf /var/lib/apt/lists/*

COPY --from=build /app/backend/MatrixAuthority.API/out .
ENTRYPOINT ["dotnet", "MatrixAuthority.API.dll"]