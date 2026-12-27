FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY LeaderboardService/LeaderboardService.csproj LeaderboardService/
RUN dotnet restore LeaderboardService/LeaderboardService.csproj
COPY LeaderboardService/ LeaderboardService/
RUN dotnet publish LeaderboardService/LeaderboardService.csproj -c Release -o /app --no-restore
RUN mkdir /data

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
# The app runs as a non-root user, which needs write access to the database folder.
COPY --from=build --chown=$APP_UID:$APP_UID /data /data
ENV ConnectionStrings__Leaderboard="Data Source=/data/leaderboard.db"
VOLUME /data
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "LeaderboardService.dll"]
