using System.Net;
using System.Net.WebSockets;
using BotC_Server.Assets.Enumerations;
using BotC_Server.Handlers.Entities;
using BotC_Server.Network.Messages;
using Newtonsoft.Json.Linq;

namespace BotC_Server.Handlers;

public class ClientHandler
{
    private static List<IClient> _connectedClients = new List<IClient>();
    private static List<PlayerClient> _playerClients = new List<PlayerClient>();
    private static List<SpectatorClient> _spectatorClients = new List<SpectatorClient>();
    private static int MaxPlayers = 6;
    private static bool gameStarted = false;

    public static void Configure(List<PlayerClient> playerClients, List<SpectatorClient> spectatorClients, int max)
    {
        _playerClients = playerClients;
        _spectatorClients = spectatorClients;
        _connectedClients.AddRange(playerClients);
        _connectedClients.AddRange(spectatorClients);
        MaxPlayers = max;
    }
    public static void Login(Guid socketID, JObject messageJSON)
    {
        if (_connectedClients.Any(c => c.ReconnectID == socketID)) return;
        var dataJToken = messageJSON["data"];
        var clientType = dataJToken["role"].ToObject<roleEnum>();
        var clientName = dataJToken["name"].ToString();
        
        //Debug Logs
        // Console.WriteLine("LOGIN ATTEMPT: " + clientType + " " + clientName);
        //TODO: reference dynamically generated maxPlayer number

        if (clientName.Length < 21)
        {
            if (_connectedClients.All(client => client.Name != clientName))
            {
                if (clientType == roleEnum.SPECTATOR)
                {
                    var spectator = new SpectatorClient(clientName, socketID, clientType);
                    _connectedClients.Add(spectator);
                    _spectatorClients.Add(spectator);
                    
                    MessageBuilder.buildHelloClientMessage(socketID);
                    SendParticipantsInfo();
                    Console.WriteLine("NEW LOGIN: " + clientType + " " + clientName);
                    return;
                }
                if (_playerClients.Count >= MaxPlayers)
                {
                    MessageBuilder.buildErrorMessage(socketID, 5);
                    return;
                }
                if (gameStarted)
                {
                    MessageBuilder.buildErrorMessage(socketID, 4);
                    return;
                }
                MessageBuilder.buildHelloClientMessage(socketID);
                var player = new PlayerClient(clientName, socketID, clientType);
                // Console.WriteLine("CREATED CLIENT");
                _connectedClients.Add(player);
                // Console.WriteLine("ADDED CLIENT");
                _playerClients.Add(player);
                // Console.WriteLine("ADDED PLAYER");
                SendParticipantsInfo();
                Console.WriteLine("NEW LOGIN: " + clientType + " " + clientName);
            }
            else
            {
                MessageBuilder.buildErrorMessage(socketID, 2);
            }
        }
        else
        {
            MessageBuilder.buildErrorMessage(socketID, 3);
        }
    }

    public static void Reconnect(Guid newSocketID, JObject messageJSON)
    {
        var dataJToken = messageJSON["data"];
        var clientName = dataJToken["name"].ToString();
        var reconnectToken = dataJToken["reconnectToken"].ToString();
        
        Console.WriteLine("New reconnect attempt by client " + clientName + " with reconnectToken " + reconnectToken);
        /*
        Console.WriteLine("New Reconnection attempt:");
        Console.WriteLine("Client Name: " + clientName);
        Console.WriteLine("Reconnect Token: " + reconnectToken);
        Console.WriteLine();
        */
        
        if (_connectedClients.Any(c => c.Name == clientName && c.ReconnectID.ToString() == reconnectToken && c.IsActive == false))
        {
            var client = _connectedClients.FirstOrDefault(c => c.Name == clientName);
            client.IsActive = true;
            MessageBuilder.buildHelloClientMessage(client.ReconnectID);
            SocketHandler.UpdateSocket(newSocketID, client.ReconnectID);
            //TODO: Reconnect Client to GameSession
        }
        else
        {
            SocketHandler.CloseConnection(newSocketID); 
        }
    }
    private static void SendParticipantsInfo()
    {
        var clientReconnectIDs = _playerClients.Select(p => p.ReconnectID).ToArray();
        clientReconnectIDs.Concat(_spectatorClients.Select(s => s.ReconnectID).ToArray()).ToArray();
        var playerNames = _playerClients.Where(p => p.IsHuman).Select(p => p.Name).ToArray();
        var spectatorNames = _spectatorClients.Select(s => s.Name).ToArray();
        var aiNames = _playerClients.Where(p => !p.IsHuman).Select(p => p.Name).ToArray();
        var readyPlayers = _playerClients.Where(p => p.IsReady).Select(p => p.Name).ToArray();

        MessageBuilder.buildParticipantsInfoMessage(clientReconnectIDs, playerNames, spectatorNames, aiNames,
            readyPlayers);
    }
    
    public static Guid[] AllClients()
    {
        return _connectedClients.Select(c => c.ReconnectID).ToArray();
    }
    
     public static void Goodbye(Guid reconnectID)
     {
         var connectedClient = _connectedClients.FirstOrDefault(c => c.ReconnectID == reconnectID);
         if (connectedClient.ClientType == roleEnum.SPECTATOR)
         {
             RemoveSpectator(connectedClient.Name);
         }
         else
         {
             RemovePlayer(connectedClient.Name);
         }
         _connectedClients.Remove(connectedClient);
     }
     
    public static void Disconnect(Guid socketID)
    {
        var connectedClient = _connectedClients.FirstOrDefault(c => c.ReconnectID == socketID);
        if (connectedClient != null)
        {
            connectedClient.IsActive = false;
        }
    }

    private static void RemoveSpectator(string name)
    {
        var spectatorClient = _spectatorClients.Find(s => s.Name == name);
        _spectatorClients.Remove(spectatorClient);
    }
    
    private static void RemovePlayer(string name)
    {
        var playerClient = _playerClients.Find(s => s.Name == name);
        _playerClients.Remove(playerClient);
    }
    
    public static bool IsPlayer(Guid socketID)
    {
        // return _connectedClients.Any(c => c.ReconnectID == reconnectID && c.ClientType == roleEnum.PLAYER);
        return _playerClients.Any(c => c.ReconnectID == socketID);
    }

    public static bool IsHuman(Guid socketID)
    {
        return _playerClients.Any(c => c.ReconnectID == socketID && c.ClientType == roleEnum.PLAYER);
    }

    public static void GameStarted()
    {
        gameStarted = true;
    }

}
