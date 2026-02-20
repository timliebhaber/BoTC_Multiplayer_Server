using BotC_Server.Assets.Enumerations;
using BotC_Server.Handlers;
using BotC_Server.Network.Messages;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;

namespace BotC_Server.Messages;

public class MessageParser
{
    private static GamePhase _currentPhase;
    
    private static Dictionary<Guid, List<characterEnum>> _characterOffers = new Dictionary<Guid, List<characterEnum>>();
    private static Dictionary<Guid, List<cardEnum>> _cardOffers = new Dictionary<Guid, List<cardEnum>>();

    public static void PlayerReadyMessage(Guid socketID, JToken dataJSON)
    {
        var playerReady = dataJSON["ready"].ToObject<bool>();
        GameSession.PlayerReady(socketID, playerReady);
    }
    
    public static void CharacterChoiceMessage(Guid socketID, JToken dataJSON)
    {
        var characterChoice = dataJSON["characterChoice"].ToObject<characterEnum>();
        if (_characterOffers[socketID].Contains(characterChoice))
        {
            GameSession.CharacterChoice(socketID, characterChoice);
        }
        else
        {
           MessageBuilder.buildErrorMessage(socketID, 7); 
        }
    }
    
    public static void CardChoiceMessage(Guid socketID, JToken dataJSON)
    {
        Console.WriteLine("NEW CARD CHOICE");
        var cardChoice = dataJSON["cards"].ToObject<List<cardEnum>>();
        var cardOffer =  _cardOffers[socketID];
        var cardChoiceEmpty = new List<cardEnum>();
        foreach (var card in cardChoice)
        {
            if (card == cardEnum.EMPTY)
            {
                var newCard = cardOffer.First();
                cardChoiceEmpty.Add(newCard);
                cardOffer.Remove(newCard);
                continue;
            }
            if (cardOffer.Contains(card))
            {
                cardOffer.Remove(card);
            }
            else
            {
                Console.WriteLine("ILLEGAL CARD CHOICE");
                MessageBuilder.buildErrorMessage(socketID, 6);
                return;
            }
        }
        var emptyEnumerator =  cardChoiceEmpty.GetEnumerator();
        for (int i = 0; i < cardChoice.Count; i++)
        {
            if (cardChoice[i] == cardEnum.EMPTY)
            {
                emptyEnumerator.MoveNext();
                cardChoice[i] = emptyEnumerator.Current;
            }
        }

        // while (cardChoice.Count < 5)
        // {
        //     var card = cardOffer.First();
        //     cardChoice.Add(card);
        //     cardOffer.Remove(card);
        // }
        Console.WriteLine("CARD CHOICE ACCEPTED");
        GameSession.CardChoice(socketID, cardChoice);
    }
    
    public static void PauseRequestMessage(Guid socketID, JToken dataJSON)
    {
        var pauseRequest = dataJSON["pause"].ToObject<bool>();
        GameSession.PauseGame(socketID, pauseRequest);
    }

    public static void SendPausedMessage(IReadOnlyList<Guid> playerSocketIDs, String playerName, bool paused)
    {
        for (int i = 0; i < (playerSocketIDs.Count()); i++)
        {
            MessageBuilder.buildPausedMessage(playerSocketIDs[i], playerName, paused);
        }
    }
    
    public static void SendCharacterOffers(IReadOnlyList<Guid> playerSocketIDs)
    {
        var charList = Enum.GetValues(typeof(characterEnum)).Cast<characterEnum>().ToList();
        var random = new Random();
        charList = charList.OrderBy(x => random.Next()).ToList();
        
        for (int i = 0, k = 0; i < (playerSocketIDs.Count()); i++, k = k + 2)
        {
            //Console.WriteLine(charList[i].ToString() + charList[i+1].ToString()); 
            MessageBuilder.buildCharOfferMessage(playerSocketIDs[i], charList[k].ToString(), charList[k+1].ToString());
            var offerList = new List<characterEnum>() { charList[k], charList[k + 1] };
            _characterOffers.Add(playerSocketIDs[i], offerList);
        } 
    }

    public static void SendCardOffer(Guid playerSocketID, List<cardEnum> cardOffer)
    {
        var cardOfferJArray = new JArray(cardOffer.Select(e => e.ToString()));
        MessageBuilder.buildCardOfferMessage(playerSocketID, cardOfferJArray);
        _cardOffers.Add(playerSocketID, cardOffer);
    }

    public static void ResetCardOffers()
    {
       _cardOffers  = new Dictionary<Guid, List<cardEnum>>();
    }
    public static List<cardEnum> AutofillCards(Guid playerSocketID)
    {
        return _cardOffers[playerSocketID].Take(5).ToList();
    }

    public static characterEnum AutofillCharacters(Guid playerSocketID)
    {
        return _characterOffers[playerSocketID][0];
    }
}