# https://hub.docker.com/_/microsoft-dotnet
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /source

# copy csproj and restore as distinct layers
COPY *.sln .
# COPY TaskManager.API/*.csproj ./TaskManager.API/
# COPY TaskManager.Application/*.csproj ./TaskManager.Application/
# COPY TaskManager.Domain/*.csproj ./TaskManager.Domain/
# COPY TaskManager.Infrastructure/*.csproj ./TaskManager.Infrastructure/
# RUN dotnet restore

# copy everything else and build app
COPY TaskManager.API/. ./TaskManager.API/
COPY TaskManager.Application/. ./TaskManager.Application/
COPY TaskManager.Domain/. ./TaskManager.Domain/
COPY TaskManager.Infrastructure/. ./TaskManager.Infrastructure/
WORKDIR /source/TaskManager.API
RUN dotnet publish -c release -o /app

# final stage/image
FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app
COPY --from=build /app ./

ENTRYPOINT ["dotnet", "TaskManager.API.dll"]