FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build

WORKDIR /source

# copy csproj and restore as distinct layers
COPY BotC_Server.csproj .
RUN dotnet restore --use-current-runtime  

# copy everything else and build app
COPY . .
RUN dotnet publish "BotC_Server.csproj"  -o /app

# final stage/image
FROM mcr.microsoft.com/dotnet/aspnet:7.0
WORKDIR /app
ENV BOARD_CONFIG=/var/lib/app/config/board.json
ENV GAME_CONFIG=/var/lib/app/config/game.json
ENV PORT=3018
ENV ASPNETCORE_URLS=http://+:$PORT
EXPOSE $PORT
EXPOSE 3018

COPY --from=build /app .
ENTRYPOINT ["dotnet", "BotC_Server.dll"]
