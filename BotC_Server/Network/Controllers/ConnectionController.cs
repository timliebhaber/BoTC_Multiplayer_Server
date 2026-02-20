using System.Diagnostics;
using BotC_Server.Handlers;
using Microsoft.AspNetCore.Mvc;

namespace BotC_Server.Controllers;

[Route("/")]
public class ConnectionController : ControllerBase
{
    private SocketHandler _SocketHandler { get; }

    public ConnectionController(SocketHandler socketHandler)
    {
        _SocketHandler = socketHandler;
    }
   
    // accepts incoming HTTP GET requests
    [HttpGet]
    public async Task Get()
    {
        // creates a new WebSocket connection for WS requests
        if (HttpContext.WebSockets.IsWebSocketRequest)
        {
            using var webSocket = await HttpContext.WebSockets.AcceptWebSocketAsync();
         
            await _SocketHandler.Handle(webSocket);
        }
    }
}