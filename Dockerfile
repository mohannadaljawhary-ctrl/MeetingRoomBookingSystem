# Stage 1: Build & Publish
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["MeetingRoomBookingSystem.Api/MeetingRoomBookingSystem.Api.csproj", "MeetingRoomBookingSystem.Api/"]
RUN dotnet restore "MeetingRoomBookingSystem.Api/MeetingRoomBookingSystem.Api.csproj"

COPY . .
WORKDIR "/src/MeetingRoomBookingSystem.Api"
RUN dotnet publish -c Release -o /app/publish /p:UseAppHost=false

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "MeetingRoomBookingSystem.Api.dll"]
