# syntax=docker/dockerfile:1
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

COPY speedcube-timer-api.slnx global.json Directory.Build.props Directory.Packages.props ./
COPY SpeedCubeTimerAPI/SpeedCubeTimerAPI.csproj SpeedCubeTimerAPI/
COPY SpeedCubeTimerAPI.Contracts/SpeedCubeTimerAPI.Contracts.csproj SpeedCubeTimerAPI.Contracts/
COPY SpeedCubeTimerAPI.Domain/SpeedCubeTimerAPI.Domain.csproj SpeedCubeTimerAPI.Domain/
COPY SpeedCubeTimerAPI.Repository/SpeedCubeTimerAPI.Repository.csproj SpeedCubeTimerAPI.Repository/
COPY SpeedCubeTimerAPI.Service/SpeedCubeTimerAPI.Service.csproj SpeedCubeTimerAPI.Service/
RUN dotnet restore SpeedCubeTimerAPI/SpeedCubeTimerAPI.csproj

COPY . .
RUN dotnet publish SpeedCubeTimerAPI/SpeedCubeTimerAPI.csproj -c Release -o /app/publish --no-restore /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:11.0
WORKDIR /app
COPY --from=build /app/publish .
USER $APP_UID
ENTRYPOINT ["dotnet", "SpeedCubeTimerAPI.dll"]