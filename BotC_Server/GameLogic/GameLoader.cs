using Newtonsoft.Json;
using System.Collections.Generic;
using System.IO;
using System.Numerics;
using System.Text.Json;
using BotC_Server.Assets.Enumerations;
using BotC_Server.Handlers;
using BotC_Server.Handlers.Gameboard;
using BotC_Server.Network.Messages;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Schema;
using JsonException = Newtonsoft.Json.JsonException;

public class GameLoader
{
    private GameConfig _gameConfig;
    private GameConfig _boardConfig;
    //Loads the GameAssets and Validates them
    public static void LoadFromAssets(string gameConfigString,string boardConfigString)
    {

       var boardConfiguration = JObject.Parse(boardConfigString);
       var gameConfiguration = JObject.Parse(gameConfigString);
       MessageBuilder.LoadConfigs(gameConfiguration, boardConfiguration);
        Console.WriteLine("JSON files are being validated...");
        if (validJsonBoard(boardConfigString) && validJsonGame(gameConfigString))
        {
            Console.WriteLine("JSON files are good to go!");
            var gameConfig = new GameConfig(gameConfigString);
            var gameBoard = new GameBoard(boardConfigString);
            GameSession.Configure(gameConfig, gameBoard);
        }
        else
        {
            Console.WriteLine("The BoardConfig or GameConfig are Invalid, please insert correct ones.");
            Environment.Exit(0);
        }
        
    }
    //Checks if the boardconfig is Valid
    public static bool validJsonBoard(String jsonString)
    {
        // JSON-Schema laden und parsen
        string schemaJson=File.ReadAllText("Assets/Schema/config/boardConfig.schema.json");
        JSchema schema = JSchema.Parse(schemaJson);

        // JSON-Validierung
        JObject jsonObject = JObject.Parse(jsonString);
        bool isValid = jsonObject.IsValid(schema);

        return isValid;
    }
    
    //Checks if the gameconfig is Valid
    public static bool validJsonGame(String jsonString)
    {
        // JSON-Schema laden und parsen
        string schemaJson=File.ReadAllText("Assets/Schema/config/gameConfig.schema.json");
        JSchema schema = JSchema.Parse(schemaJson);
        
        // JSON-Validierung
        JObject jsonObject = JObject.Parse(jsonString);
        bool isValid = jsonObject.IsValid(schema);

        return isValid;
    }
}

    
public class GameConfig
{
    public int StartLembas { get; set; }
    public int ShotLembas { get; set; }
    public int CardSelectionTimeout { get; set; }
    public int CharacterChoiceTimeout { get; set; }
    public int RiverMoveCount { get; set; }
    public int ServerIngameDelay { get; set; }
    public int ReviveRounds { get; set; }
    public int MaxRounds { get; set; }

    public GameConfig(string gameConfigurationString)
    {
        var gameConfiguration = JObject.Parse(gameConfigurationString);

        try
        {
            StartLembas = gameConfiguration.GetValue("startLembas").ToObject<int>();
            ShotLembas = gameConfiguration.GetValue("shotLembas").ToObject<int>();
            CardSelectionTimeout = gameConfiguration.GetValue("cardSelectionTimeout").ToObject<int>();
            CharacterChoiceTimeout = gameConfiguration.GetValue("characterChoiceTimeout").ToObject<int>();
            RiverMoveCount = gameConfiguration.GetValue("riverMoveCount").ToObject<int>();
            ServerIngameDelay = gameConfiguration.GetValue("serverIngameDelay").ToObject<int>();
            ReviveRounds = gameConfiguration.GetValue("reviveRounds").ToObject<int>();
            MaxRounds = gameConfiguration.GetValue("maxRounds").ToObject<int>();
        }
        catch (System.NullReferenceException)
        {
        } 
    }
}

