using BotC_Server.Handlers;
using BotC_Server.Handlers.Gameboard;
using Microsoft.Extensions.Configuration;

//TODO: evaluate/handle args (board + game configs)

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddSingleton<SocketHandler>();
builder.Services.AddSingleton<MessageHandler>();
try
{
    var boardConfigPath = Environment.GetEnvironmentVariable("BOARD_CONFIG") ?? "/var/lib/app/config/board.json";
    var gameConfigPath = Environment.GetEnvironmentVariable("GAME_CONFIG") ?? "/var/lib/app/config/game.json";
    
    // var boardConfigString = File.ReadAllText("Assets/Configs/boardconfig.json");
    // var gameConfigString = File.ReadAllText("Assets/Configs/gameconfig.json");
    
    var boardConfigString = File.ReadAllText(boardConfigPath);
    var gameConfigString = File.ReadAllText(gameConfigPath);
    var gameConfig = new GameConfig(gameConfigString);
    var gameBoard = new GameBoard(boardConfigString);

    GameLoader.LoadFromAssets(gameConfigString, boardConfigString);
} catch (Exception e) {
    Console.WriteLine("Error reading json configs: " + e);
    throw;
}

var gameSession = Task.Run(() => GameSession.Start());

var port = int.Parse(Environment.GetEnvironmentVariable("PORT") ?? "3018");
// builder.WebHost.UseUrls($"http://127.0.0.1:{port}");


var app = builder.Build();
app.UseWebSockets();

app.MapControllers();

Console.WriteLine("RUNNING APP");
//GameSession.Start();
app.Run();
