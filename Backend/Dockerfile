FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy only csproj and sln files first for better caching
COPY ./Backend/KanbanSystem.sln ./Backend/
COPY ./Backend/src/API/KanbanSystem.API.csproj ./Backend/src/API/
COPY ./Backend/src/Application/KanbanSystem.Application.csproj ./Backend/src/Application/
COPY ./Backend/src/Core/KanbanSystem.Core.csproj ./Backend/src/Core/
COPY ./Backend/src/Infrastructure/KanbanSystem.Infrastructure.csproj ./Backend/src/Infrastructure/

WORKDIR /src/Backend

# Restore dependencies (cached if csproj files haven't changed)
RUN dotnet restore KanbanSystem.sln

# Copy the rest of the source code
WORKDIR /src
COPY ./Backend/ ./Backend/

WORKDIR /src/Backend/src/API

# Build and publish
RUN dotnet publish KanbanSystem.API.csproj -c Release -o /app/publish /p:PublishTrimmed=false --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish ./

ENV ASPNETCORE_URLS=http://+:80
EXPOSE 80

VOLUME ["/data"]

ENTRYPOINT ["dotnet", "KanbanSystem.API.dll"]
