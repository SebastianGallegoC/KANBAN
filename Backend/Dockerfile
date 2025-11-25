FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution and projects
COPY ./Backend/ ./Backend/

WORKDIR /src/Backend/src/API

# Restore and publish
RUN dotnet restore ../../KanbanSystem.sln
RUN dotnet publish KanbanSystem.API.csproj -c Release -o /app/publish /p:PublishTrimmed=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish ./

ENV ASPNETCORE_URLS=http://+:5000
EXPOSE 5000

VOLUME ["/data"]

ENTRYPOINT ["dotnet", "KanbanSystem.API.dll"]
