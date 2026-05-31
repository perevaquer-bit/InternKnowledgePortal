# InternKnowledgePortal — Unified service Dockerfile for Render deployment

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copy project files for restore
COPY ["InternKnowledgePortal/InternKnowledgePortal.csproj", "InternKnowledgePortal/"]
COPY ["Shared/Shared.csproj", "Shared/"]
RUN dotnet restore "InternKnowledgePortal/InternKnowledgePortal.csproj"

# Copy everything and build
COPY . .
WORKDIR "/src/InternKnowledgePortal"
RUN dotnet build "InternKnowledgePortal.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "InternKnowledgePortal.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

# Render uses PORT env var, fallback to 8080 if not set
ENV ASPNETCORE_ENVIRONMENT=Production
ENTRYPOINT ["sh", "-c", "dotnet InternKnowledgePortal.dll --urls http://+:${PORT:-8080}"]