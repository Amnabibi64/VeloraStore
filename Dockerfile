# Stage 1: Build application
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

# Copy project file
COPY ["VeloraStore.csproj", "./"]

# Restore packages
RUN dotnet restore "VeloraStore.csproj"

# Copy remaining project files
COPY . .

# Publish application
RUN dotnet publish "VeloraStore.csproj" \
    -c Release \
    -o /app/publish \
    /p:UseAppHost=false

# Stage 2: Run application
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

COPY --from=build /app/publish .

# Application port
ENV ASPNETCORE_URLS=http://+:8080

EXPOSE 8080

# Start application
ENTRYPOINT ["dotnet", "VeloraStore.dll"]