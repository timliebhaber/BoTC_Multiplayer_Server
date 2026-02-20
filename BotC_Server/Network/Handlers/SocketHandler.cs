using System.Net.WebSockets;
using System.Text;

namespace BotC_Server.Handlers;

//Handles low-level WebSocket communication:
//-receives messages from connected clients and hands them to the MessageHandler
//-lets MessageHandler send messages to connected client by calling WriteMessage(), consider making method to make WriteMessage() private
public class SocketHandler
{
    public static Dictionary<Guid, WebSocket> connectedSockets = new Dictionary<Guid, WebSocket>();

    private MessageHandler _messageHandler { get; }

    public SocketHandler(MessageHandler messageHandler)
    {
        _messageHandler = messageHandler;
    }
    
    //Listens for incoming Messages
    public async Task Handle(WebSocket webSocket)
    {
        var socketID = Guid.NewGuid();
        connectedSockets.Add(socketID, webSocket);
//        Console.WriteLine("New WebSocketConnection with ID " + socketID.ToString());
        // listen for incoming messages while WebSocket connection persists
        while (webSocket.State == WebSocketState.Open)
        {
            var messageString = await ReadMessage(webSocket);
            // upon receiving a message, pass the message to the MessageHandler
            if (messageString != null)
            {
//                Console.WriteLine("New Message received: " + messageString);
 //               Console.WriteLine();
                await _messageHandler.evaluateMessage(socketID, messageString);
            }
        }
        ClientHandler.Disconnect(socketID);
    }

    internal static async Task WriteMessage(Guid socketID, string messageString)
    {
        var webSocket = connectedSockets[socketID];
        if (webSocket.State == WebSocketState.Open)
        {
            var bytes = Encoding.Default.GetBytes(messageString);
            var arraySegment = new ArraySegment<byte>(bytes);
            await webSocket.SendAsync(arraySegment, WebSocketMessageType.Text, true, CancellationToken.None);
        }
    }
    
    private async Task<string> ReadMessage(WebSocket webSocket)
    {
        var arraySegment = new ArraySegment<byte>(new byte[4096]);
        var receivedMessage = await webSocket.ReceiveAsync(arraySegment, CancellationToken.None);
        if (receivedMessage.MessageType == WebSocketMessageType.Text)
        {
            var message = Encoding.Default.GetString(arraySegment).TrimEnd('\0');
            if (!string.IsNullOrWhiteSpace(message))
            {
                return message;
            }
        }
        return null;
    }

    public static void UpdateSocket(Guid currentSocketId, Guid oldSocketId)
    {
        var socket = connectedSockets[currentSocketId];
        connectedSockets.Add(oldSocketId, socket);
        connectedSockets.Remove(currentSocketId);
    }

    public static async Task CloseConnection(Guid socketID)
    {
        var webSocket = connectedSockets[socketID];
        webSocket.CloseOutputAsync(WebSocketCloseStatus.NormalClosure, string.Empty, CancellationToken.None);
    }
}

