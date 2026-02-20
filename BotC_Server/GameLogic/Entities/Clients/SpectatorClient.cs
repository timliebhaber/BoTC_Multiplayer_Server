using BotC_Server.Assets.Enumerations;

namespace BotC_Server.Handlers.Entities;

public class SpectatorClient : IClient
{
    public string Name { get; }
    public Guid ReconnectID { get; }
    public roleEnum ClientType { get; }
    public bool IsActive { get; set; }
    public SpectatorClient(string name, Guid reconnectId, roleEnum clientType)
    {
        Name = name;
        IsActive = true;
        ReconnectID = reconnectId;
        ClientType = clientType;
    }
}