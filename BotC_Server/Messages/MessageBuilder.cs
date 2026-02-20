using BotC_Server.Assets.Enumerations;
using BotC_Server.GameLogic.Entities.Gameboard;
using BotC_Server.Handlers;
using Microsoft.VisualStudio.TestPlatform.Utilities;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Linq;

namespace BotC_Server.Network.Messages;

public class MessageBuilder
{
    private static string[] errorMessages = new string[] {"", "Can't connect to server.", "Name already taken.", "Name is too long.", "Game has already started", "Maximum Amount of players has been reached." , "Not a valid card.", "Not a valid Character.", "Timeout on Card Selection.", "Timeout on Character Selection.", "Game is currently paused."};
    
    //TODO: reference dynamically generated game- and boardconfig
    private static JObject _boardConfig { get; set; }

    private static JObject _gameConfig { get; set; }

    private static JsonSerializerSettings settings = new JsonSerializerSettings
    {
        Converters = new List<JsonConverter> { new StringEnumConverter()}
    };

    public static void newMessage(Guid socketID, string type, JObject data)
    { 
        var response = new JObject();
        
        response.Add("message", type); 
        response.Add("data", data);

        SocketHandler.WriteMessage(socketID, response.ToString());

    }

    private static void newMessage(Guid[] socketIDs, string type, JObject data)
    {
        var response = new JObject();
        response.Add("message", type);
        response.Add("data", data);

        foreach (var socketID in socketIDs)
        {
            SocketHandler.WriteMessage(socketID, response.ToString());
        }
    }

    public static void buildInvalidMessageMessage(Guid socketID, string messageString)
   {
       var data = new JObject { { "invalidMessage", messageString } };
       newMessage(socketID, "INVALID_MESSAGE", data);
   }
   
   public static void buildHelloClientMessage(Guid reconnectID)
   {
       var data = new JObject { { "reconnectToken", reconnectID.ToString()}, {"boardConfig", _boardConfig}, {"gameConfig", _gameConfig} };
       newMessage(reconnectID, "HELLO_CLIENT", data);
   }

   public static void buildErrorMessage(Guid socketID, int errorCode)
   {
       var data = new JObject { { "errorCode", errorCode },  {"reason", errorMessages[errorCode]} };
       newMessage(socketID, "ERROR", data);
   }
   public static void buildCharOfferMessage(Guid socketID, string char1, string char2)
   {
       var data = new JObject();
       data["characters"] = new JArray { char1, char2 };
       newMessage(socketID, "CHARACTER_OFFER", data);
   }
   
   public static void buildParticipantsInfoMessage(Guid[] socketIDs, string[] players, string[] spectators, string[] ais, string[] readyPlayers)
   {
       var data = new JObject();
       data["players"] = JArray.FromObject(players);
       data["spectators"] = JArray.FromObject(spectators);
       data["ais"] = JArray.FromObject(ais);
       data["readyPlayers"] = JArray.FromObject(readyPlayers);
       newMessage(socketIDs, "PARTICIPANTS_INFO", data);
   }

   public static void buildPausedMessage(Guid socketID, string playerName, bool paused)
   {
       var data = new JObject(){{"playerName", playerName}, {"paused", paused}};
       newMessage(socketID, "PAUSED", data);
   }
   public static void GameStartMessage(Guid[] socketIDs)
   {
       var data = new JObject();
       newMessage(socketIDs, "GAME_START", data);
   } 
   
    public static void buildRoundStartMessage(Guid[] socketIDs, List<PlayerState> playerStates)
      {
          var data = new JObject(); 
          var stateArray = new JArray(); 
          foreach (var playerState in playerStates)
          {
              var json = JToken.FromObject(playerState, JsonSerializer.Create(settings));
              stateArray.Add(json);
          }
          data["playerStates"] = stateArray;
          newMessage(socketIDs, "ROUND_START", data);
      } 
   public static void buildCardOfferMessage(Guid socketID, JArray cardOffer)
   {
       var data = new JObject();
       data["cards"] = cardOffer;
       newMessage(socketID, "CARD_OFFER", data);
   }

   public static void GameStateMessage(Guid[] socketIDs, List<PlayerState> playerStates, List<LembasField[]> boardStates, int round)
   {
       var data = new JObject();
       var playerStateArray = FormatPlayerStateArray(playerStates);
       var boardStateArray = FormatBoardStateArray(boardStates);
       data["playerStates"] = playerStateArray;
       data["boardState"] = boardStateArray;
   }
   
   public static void GameStateMessage(Guid[] socketIDs, List<PlayerState> playerStates, LembasField[] lembasFields, int round)
   {
       var data = new JObject();
       var playerStateArray = FormatPlayerStateArray(playerStates);
       var boardState = new JObject { { "lembasFields", JArray.FromObject(lembasFields) } };
       data["playerStates"] = playerStateArray;
       data["boardState"] = boardState;
       data["currentRound"] = round;
       newMessage(socketIDs, "GAME_STATE", data);
   }
   public static void buildCardEventMessage(string player, cardEnum card, List<PlayerState[]> playerStates, List<LembasField[]> boardStates)
   {
       var socketIDs = ClientHandler.AllClients();
       
       var data = new JObject();
       var playerStateArray = FormatMultiplePlayerStatesArray(playerStates);
       var boardStateArray = FormatBoardStateArray(boardStates);
       
       data["playerName"] = player;
       data["card"] = card.ToString();
       data["playerStates"] = playerStateArray;
       data["boardStates"] = boardStateArray;
       
       newMessage(socketIDs, "CARD_EVENT", data);
   }

   public static void buildShotEventMessage(string player, string playerTarget, List<PlayerState> playerStates)
   {
             var data = new JObject();
              
              var stateArray = new JArray();
              foreach (var playerState in playerStates)
              {
                  var json = JToken.FromObject(playerState, JsonSerializer.Create(settings));
                  stateArray.Add(json);
              }
              
              data["shooterName"] = player;
              data["targetName"] = playerTarget;
              data["playerStates"] = stateArray;
               
              var socketIDs = ClientHandler.AllClients();
                      
              newMessage(socketIDs, "SHOT_EVENT", data);
   }

   public static void RiverEventMessage(string player, List<PlayerState[]> playerStates, List<LembasField[]> boardStates)
   {
       var socketIDs = ClientHandler.AllClients();
       
       var data = new JObject();
       var playerStateArray = FormatMultiplePlayerStatesArray(playerStates);
       var boardStateArray = FormatBoardStateArray(boardStates);
       
       data["playerName"] = player;
       data["playerStates"] = playerStateArray;
       data["boardStates"] = boardStateArray;
             
       newMessage(socketIDs, "CARD_EVENT", data);
   }

   public static void EagleEventMessage(string player, List<PlayerState> playerStates)
   {
       var socketIDs = ClientHandler.AllClients();
       
       var data = new JObject();
       var playerStateArray = FormatPlayerStateArray(playerStates);
       
       data["playerName"] = player;
       data["playerStates"] = playerStateArray;
             
       newMessage(socketIDs, "CARD_EVENT", data);
   }
   public static void sendPausedMessage(string player, bool paused)
   {
       var  socketIDs = ClientHandler.AllClients();
       var data = new JObject();
       data["playerName"] = player;
       data["paused"] = paused;
       newMessage(socketIDs, "ROUND_START", data);
   }  
   
   public static void GameEndMessage(Guid[] socketIDs, List<PlayerState> playerStates, string playerName)
   {
       var data = new JObject();
       var stateArray = new JArray();
       foreach (var playerState in playerStates)
       {
           //var json = JObject.FromObject(playerState);
           var json = JToken.FromObject(playerState, JsonSerializer.Create(settings));
            //var json = JsonConvert.SerializeObject(playerState, new Newtonsoft.Json.Converters.StringEnumConverter());
           stateArray.Add(json);
       }
       data["playerStates"] = stateArray;
       data["winner"] = playerName;
       newMessage(socketIDs, "GAME_END", data);
   }  
   private static JArray FormatPlayerStateArray(List<PlayerState> playerStates)
   {
       var stateArray = new JArray();
       foreach (var playerState in playerStates)
       {
           var json = JToken.FromObject(playerState, JsonSerializer.Create(settings));
           stateArray.Add(json);
       }
       return stateArray;
   }
   private static JArray FormatMultiplePlayerStatesArray(List<PlayerState[]> playerStateList)
   {
       var stateArray = new JArray();
       foreach (var playerStateArray in playerStateList)
       {
           JArray playerStates = new JArray();
           foreach (var playerState in playerStateArray)
           { 
               var json = JToken.FromObject(playerState, JsonSerializer.Create(settings));
               playerStates.Add(json);
           }
           // JArray playerStateArray = JArray.FromObject(array);
           // var playerStateArray = JArray.FromObject(playerStates)
           stateArray.Add(playerStates);
       }
       return stateArray;
   }
   private static JArray FormatBoardStateArray(List<LembasField[]> lembasFieldsList)
   {
        JArray boardStatesArray = new JArray();
       
               foreach (var lembasFieldsArray in lembasFieldsList)
               {
                   var boardStateObject = new JObject();
                   var lembasFieldArray = new JArray();
       
                   foreach (LembasField lembasField in lembasFieldsArray)
                   {
                       var lembasFieldObject = new JObject();
                       lembasFieldObject.Add("position", new JArray(lembasField.position));
                       lembasFieldObject.Add("amount", lembasField.amount);
                       lembasFieldArray.Add(lembasFieldObject);
                   }
       
                   boardStateObject.Add("lembasFields", lembasFieldArray);
                   boardStatesArray.Add(boardStateObject);
               }
       
               return boardStatesArray;
   }
   public static void LoadConfigs(JObject gameConfig, JObject boardConfig)
   {
       _gameConfig = gameConfig;
       _boardConfig = boardConfig;
   }
}

