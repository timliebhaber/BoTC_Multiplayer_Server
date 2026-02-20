using BotC_Server.Assets.Enumerations;

namespace BotC_Server.Handlers.Entities;

public interface IClient
{
    public string Name { get; }
    public Guid ReconnectID { get; }
    public roleEnum ClientType { get; }
    public bool IsActive { get; set; }
}