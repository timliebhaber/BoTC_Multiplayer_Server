using BotC_Server.Assets.Enumerations;

namespace BotC_Server.Handlers.Entities;
public class PlayerClient : IClient
{
    public string Name { get; } 
    public Guid ReconnectID { get; set; }
    public List<cardEnum> CardDeck { get; set; }
    public List<cardEnum> CardChoice { get; set; }
    public bool IsReady{ get; set; }
    public bool IsHuman { get; }
    public roleEnum ClientType { get; }
    public bool ChoseCharacter { get; set; }
    public bool ChoseCards { get; set; }
    public bool IsActive { get; set; }
    
    public PlayerClient(string name, Guid socketID, roleEnum clientType)
    {
        Name = name;
        ReconnectID = socketID;
        ClientType = clientType;
        IsReady = false;
        ChoseCharacter = false;
        ChoseCards = false;
        IsActive = true;
        if (clientType == roleEnum.PLAYER)
        {
            IsHuman = true;
        }
        else
        {
            IsHuman = false;
        }
    }
}
