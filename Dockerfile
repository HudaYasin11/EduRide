# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy project file and restore dependencies
COPY ["EduRideCode/EduRideCode/EduRideCode.csproj", "EduRideCode/EduRideCode/"]
RUN dotnet restore "EduRideCode/EduRideCode/EduRideCode.csproj"

# Copy the remaining project files
COPY EduRideCode/EduRideCode/ EduRideCode/EduRideCode/
WORKDIR "/src/EduRideCode/EduRideCode"

# Build and publish release binaries
RUN dotnet publish "EduRideCode.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "EduRideCode.dll"]
