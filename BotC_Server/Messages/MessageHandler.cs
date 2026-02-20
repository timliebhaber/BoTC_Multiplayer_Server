using System.Collections;
using System.Net.WebSockets;
using BotC_Server.Messages;
using BotC_Server.Network.Messages;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Schema;

namespace BotC_Server.Handlers;

public class MessageHandler
{
    private static GamePhase _currentPhase;
    private static readonly IDictionary<string, JSchema> _messageSchemas = new Dictionary<string, JSchema>();
    
    public MessageHandler()
    {
        // import json Schemas for Validation
        var helloServer = JSchema.Parse(File.ReadAllText("Assets/Schema/login/helloServer.schema.json"));
        var playerReady = JSchema.Parse(File.ReadAllText("Assets/Schema/login/playerReady.schema.json"));
        var characterChoice = JSchema.Parse(File.ReadAllText("Assets/Schema/login/characterChoice.schema.json"));
        var reconnect = JSchema.Parse(File.ReadAllText("Assets/Schema/login/reconnect.schema.json"));
        var goodByeServer = JSchema.Parse(File.ReadAllText("Assets/Schema/global/goodbyeServer.schema.json"));
        var cardChoice = JSchema.Parse(File.ReadAllText("Assets/Schema/ingame/cardChoice.schema.json"));
        var pauseRequest = JSchema.Parse(File.ReadAllText("Assets/Schema/ingame/pauseRequest.schema.json"));
        
        _messageSchemas.Add("HELLO_SERVER", helloServer);  
        _messageSchemas.Add("PLAYER_READY", playerReady);  
        _messageSchemas.Add("CHARACTER_CHOICE", characterChoice);  
        _messageSchemas.Add("RECONNECT", reconnect);  
        _messageSchemas.Add("GOODBYE_SERVER", goodByeServer);  
        _messageSchemas.Add("CARD_CHOICE", cardChoice);  
        _messageSchemas.Add("PAUSE_REQUEST", pauseRequest);
    }

    public async Task evaluateMessage(Guid socketID, string messageString)
    {
        try // evaluate if the message is a JSON, has a valid message type and if it can be validated against that type
        {
            var messageJSON = JObject.Parse(messageString); // will throw exception if message isn't valid JSON
            var messageType = messageJSON["message"].ToString();
            var dataJSON = messageJSON["data"];
            
            if (messageJSON.IsValid(getMessageSchema(messageType))) // will throw exception for invalid messageType or invalid message format
            {
                switch (messageType) // handle message according to type
                {
                   case "HELLO_SERVER":
                       ClientHandler.Login(socketID, messageJSON);
                      break; 
                   case "RECONNECT":
                       ClientHandler.Reconnect(socketID, messageJSON);
                       break;
                   case "GOODBYE_SERVER":
                       ClientHandler.Goodbye(socketID);
                       break;
                   default:
                       if (ClientHandler.IsPlayer(socketID))
                       {
                           switch (_currentPhase)
                           {
                               case GamePhase.Lobby:
                                   if (messageType == "PLAYER_READY")
                                   {
                                       MessageParser.PlayerReadyMessage(socketID, dataJSON);
                                       //else update value and sendParticipantsOffer()
                                   }
                                   break;
                               case GamePhase.CharSelect:
                                   if (messageType == "CHARACTER_CHOICE") MessageParser.CharacterChoiceMessage(socketID, dataJSON);
                                   break;
                               case GamePhase.CardPhase:
                                   if (messageType == "CARD_CHOICE") MessageParser.CardChoiceMessage(socketID, dataJSON);
                                   break;
                               case GamePhase.Round:
                                   if (ClientHandler.IsHuman(socketID))
                                   {
                                       if (messageType == "PAUSE_REQUEST") MessageParser.PauseRequestMessage(socketID, dataJSON);
                                   }
                                   break;
                               default:
                                   //handle Timeout;
                                   break;
                           }
                       }
                       break;
                }
            }
            else throw new JsonReaderException();
        }
        catch (JsonReaderException e)
        {
            // send INVALID_MESSAGE
            MessageBuilder.buildInvalidMessageMessage(socketID, messageString);
            SocketHandler.CloseConnection(socketID);
            //throw;
        }
    }
    
    public static void UpdateGamePhase(GamePhase gamePhase)
    {
        _currentPhase = gamePhase;
    }
    
    //TODO: replace with MessageTypeEnum 
    public static JSchema getMessageSchema(string messageType)
    { 
        if (_messageSchemas.TryGetValue(messageType, out var schema)) 
        {
                return schema;
        }
        throw new JsonReaderException();
    } 
}