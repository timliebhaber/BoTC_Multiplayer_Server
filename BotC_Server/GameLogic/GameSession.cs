using System.Net;
using System.Security.AccessControl;
using BotC_Server.Assets.Enumerations;
using BotC_Server.Handlers.Entities;
using BotC_Server.Handlers.Gameboard;
using BotC_Server.Messages;
using BotC_Server.Network.Messages;
using Newtonsoft.Json.Linq;
using Xunit.Abstractions;

namespace BotC_Server.Handlers;

public class GameSession
{
    private static List<PlayerClient> _playerClients = new List<PlayerClient>();
    public static List<PlayerState> _playerStates = new List<PlayerState>();
    private static List<PlayerState> _disconnectedPlayers = new List<PlayerState>();
    private static List<SpectatorClient> _spectatorClients = new List<SpectatorClient>();
    public static readonly ITestOutputHelper output;
    private static GameConfig GameConfig { get; set; }
    private static GameBoard GameBoard { get; set; }

    //    private GameState gameState;
    private static GamePhase _currentPhase;
    private bool PlayersReady { get; set; }
    private static int MaxPlayers { get; set; }

    private static List<int[]> SpawnPoints { get; set; }
    private static List<directionEnum> SpawnPointDirections { get; set; }
    private static int MaxRounds { get; set; }
    
    // Default
    private static List<cardEnum> DefaultCardDeck { get; set; }
    
    // pauseGame/pausePlayerReconnectID will be updated by MessageHandler
     private static ManualResetEventSlim pauseEvent = new ManualResetEventSlim(true);
     private static PlayerClient pausePlayer;
     public static bool IsPaused
     {
         get { return !pauseEvent.IsSet; }
         set
         { 
             if (value)
             {
                 pauseEvent.Reset();
                 MessageBuilder.sendPausedMessage(pausePlayer.Name, true);
             }
             else
             {
                 pauseEvent.Set();
                 MessageBuilder.sendPausedMessage(pausePlayer.Name, false);
                     
             }
         }
    }
     
    public static Guid pausePlayerReconnectID;

    public static void Configure(GameConfig gameConfig, GameBoard gameBoard)
    {
        GameConfig = gameConfig;
        GameBoard = gameBoard;
        SpawnPoints = gameBoard.spawnFields;
        SpawnPointDirections = gameBoard.spawnFieldsDirections;
        _playerClients = new List<PlayerClient>();
        _spectatorClients = new List<SpectatorClient>();
        // MaxPlayers = SpawnPoints.Count;
        MaxRounds = gameConfig.MaxRounds;
        EventHandler.Configure(gameConfig, gameBoard, _playerStates);
        ClientHandler.Configure(_playerClients, _spectatorClients, SpawnPoints.Count);
        _currentPhase = GamePhase.Lobby;
        pauseEvent = new ManualResetEventSlim(true);
        // IsPaused = false;

    }
    //Overload Configure for testing purposes
    public static void Configure(GameConfig gameConfig, GameBoard gameBoard, List<PlayerState> players)
    {

        GameConfig = gameConfig;
        _playerStates = players;
        GameBoard = gameBoard;
        
        _playerClients = new List<PlayerClient>();

        EventHandler.Configure(gameConfig, gameBoard, _playerStates);
        
        _currentPhase = GamePhase.Lobby;
    }

    public static async Task Start()
    {
        //Lobby
        _currentPhase = GamePhase.Lobby;
        Console.WriteLine("Gamesession has been started, waiting for players to connect");
        /*
         Console.WriteLine("DEBUG: \n");
        Console.WriteLine("EAGLE FIELDS: \n");
        foreach (var eagleField in GameBoard.EagleFields)
        {
            Console.Write("[" + eagleField[0] + "," + eagleField[1] + "] ");
        }
        Console.WriteLine("ALL FIELD TYPES: ");
        for (int i = 0; i < GameBoard.Width; i++)
        {
            for (int j = 0; j < GameBoard.Height; j++)
            {
               Console.Write(" [" + i + "," + j + "] "); 
               Console.Write(GameBoard.Field(new int[]{ i, j}).TileType);
            } 
            Console.WriteLine();
        }
        Console.WriteLine();
        */
        while (_currentPhase == GamePhase.Lobby)
        {    
            if (_playerClients.Count < 2 || !_playerClients.All(p => p.IsReady))
            {
                await Task.Delay(1000); // waits for 1 second before next check
                continue;
            }
            // if (_playerClients.Count < 2) continue;;
            // if (!_playerClients.All(p => p.IsReady)) continue;
            Console.WriteLine("All players are ready");
            _currentPhase = GamePhase.CharSelect;
            MessageHandler.UpdateGamePhase(GamePhase.CharSelect);
            SendGameStartMessage();
            //Create PlayerStates:
        }
        
        // Send out character offers
        Thread.Sleep(TimeSpan.FromMilliseconds(GameConfig.ServerIngameDelay));
        SendCharacterOffers();
        Console.WriteLine("Sent out character offers, waiting for responses");
        //Task that checks if every player has selected a character
        var charactersLocked = AllCharactersLocked();
        //Task that waits until CharChoiceTimeout runs out
        var characterTimeoutTask = Task.Delay(TimeSpan.FromMilliseconds(GameConfig.CharacterChoiceTimeout));
        
        // Wait until either all players have selected a character or until character selection timeout
        await Task.WhenAny(characterTimeoutTask, charactersLocked);
        
        // timeout has run out -> some characters haven't been locked in 
        if (characterTimeoutTask.IsCompleted)
        {
            Console.WriteLine("Character selection timeout has run out, automatically selecting characters for players that didn't choose a character");
            AutofillCharacters();
        }

        // All characters have been locked in succesfully
        Console.WriteLine("All Characters have been locked in");
        SendGameStateMessage(1);

        //GAME START
        // New Round - repeat until game over
        for (int Rounds = 1; Rounds <= MaxRounds; Rounds++)
        {
           
            Console.WriteLine();
            Thread.Sleep(TimeSpan.FromMilliseconds(GameConfig.ServerIngameDelay));
            Console.WriteLine("ROUND " + Rounds + " STARTING");
            //check for disconnected players
            if (_playerClients.Any(p => !p.IsActive))
            {
                foreach (var player in _playerClients.Where(p => !p.IsActive))
                {
                    var state = _playerStates.Find(p => p.playerName == player.Name);
                   _disconnectedPlayers.Add(state);
                   _playerStates.Remove(state);
                }  
            }

            foreach (var player in _disconnectedPlayers)
            {
                var client = _playerClients.Find(p => p.Name == player.playerName);
                if (!client.IsActive)
                {
                    _disconnectedPlayers.Remove(player);
                    _playerStates.Add(player);
                    client.IsActive = true;
                }

            }
            //revive all players with timeout 0, timeout--
            foreach (var player in _playerStates.Where(p => p.suspended > 0))
            {
                player.suspended--;
                Console.WriteLine("SUSPENSION: " + player.playerName + " suspended: " + (player.suspended+1) + " -> " + player.suspended);
            }
            
            //PLANUNGSPHASE
            // Console.WriteLine("UPDATING PHASE");
            _currentPhase = GamePhase.CardPhase;
            // Console.WriteLine("UPDATING PHASE1");
            MessageHandler.UpdateGamePhase(GamePhase.CardPhase);

            // pauseEvent.Wait();
            Console.WriteLine("SENDING CARD OFFERS");
            // Send out card offers
            
            Thread.Sleep(TimeSpan.FromMilliseconds(GameConfig.ServerIngameDelay));
            SendCardOffers();
            Console.WriteLine("waiting for responses..");

            //Task that checks if every player has selected a card
            var cardsPicked = AllCardsLocked();
            //Task that waits until CardChoiceTimeout runs out
            var cardTimeoutTask = Task.Delay(TimeSpan.FromMilliseconds(GameConfig.CardSelectionTimeout));
            
            // Wait until either all players have selected a card or until card selection timeout
            await Task.WhenAny(cardTimeoutTask, cardsPicked);
            
            // timeout has run out -> some cards haven't been locked in 
            if (cardTimeoutTask.IsCompleted)
            {
                Console.WriteLine(" card selection timeout has run out, automatically selecting cards for players that didn't choose a card");
                AutofillCards();
            }

            Console.WriteLine(" all Cards have been locked in"); 
            
            SendRoundStart();
            _currentPhase = GamePhase.Round;
            //RUNDENPHASE 
            
            Console.WriteLine();
            Console.WriteLine("ZUGPHASE"); 
            //ZUGRUNDE - Repeat 5 times
            for (int i = 1; i <= 5; i++)
            {
                Console.WriteLine("ZUGRUNDE " + i);
                var turnOrder = SetturnOrder();
                
                //BEWEGUNGSPHASE
                Console.WriteLine("BEWEGUNGSPHASE");
                foreach (var player in turnOrder)
                {
                    var card = _playerClients.First(p => p.Name == player.playerName).CardChoice[i-1];
                    Console.WriteLine("\nCARD EVENT: " + card + " by "+ player.playerName);
                    pauseEvent.Wait();
                    EventHandler.CardEvent(player, card);
                }
                
                //Aktionsphase
                Console.WriteLine();
                Console.WriteLine("\nAKTIONSPHASE");
                /*
                Console.WriteLine("ALL FIELD TYPES: ");
                for (int f = 0; f < GameBoard.Width; f++)
                {
                    for (int j = 0; j < GameBoard.Height; j++)
                    {
                        Console.Write(" [" + f + "," + j + "] "); 
                        Console.Write(GameBoard.Field(new int[]{ f, j}).TileType);
                    } 
                    Console.WriteLine();
                }
                Console.WriteLine();
                */
                
                Console.WriteLine("\nSHOT EVENTS\n");
                foreach (var player in turnOrder)
                {
                    Console.WriteLine(player.playerName + ": [" + player.currentPosition[0] + "," + player.currentPosition[1] + "] " + player.direction + " HP: " + player.lives + " L: " + player.lembasCount + " | ");
                }
                Console.WriteLine();
                pauseEvent.Wait();
                EventHandler.ShotEvent(turnOrder);
                
                /*
                for (int f = 0; f < GameBoard.Width; f++)
                {
                    for (int j = 0; j < GameBoard.Height; j++)
                    {
                        Console.Write(" [" + f + "," + j + "] "); 
                        Console.Write(GameBoard.Field(new int[]{ f, j}).TileType);
                    } 
                    Console.WriteLine();
                }
                Console.WriteLine();            */    
                Console.WriteLine("\nRIVER EVENTS");
                foreach (var player in turnOrder)
                {
                    Console.WriteLine(player.playerName + ": [" + player.currentPosition[0] + "," + player.currentPosition[1] + "] " + player.direction + " HP: " + player.lives + " L: " + player.lembasCount + " | ");
                }
                Console.WriteLine();
                pauseEvent.Wait();
                EventHandler.RiverEvent(turnOrder);
                
                /*
                for (int f = 0; f < GameBoard.Width; f++)
                {
                    for (int j = 0; j < GameBoard.Height; j++)
                    {
                        Console.Write(" [" + f + "," + j + "] "); 
                        Console.Write(GameBoard.Field(new int[]{ f, j}).TileType);
                    } 
                    Console.WriteLine();
                }
                */
                Console.WriteLine("\nEAGLE EVENTS");
                foreach (var player in turnOrder)
                {
                    Console.WriteLine(player.playerName + ": [" + player.currentPosition[0] + "," + player.currentPosition[1] + "] " + player.direction + " HP: " + player.lives + " L: " + player.lembasCount + " | ");
                }
                Console.WriteLine();
                pauseEvent.Wait();
                EventHandler.EagleEvent(turnOrder);
                
                Console.WriteLine("CHECKING CHECKPOINTS");
                CheckCheckpoints();
                if (GameIsOver())
                {
                    var finalWinner = _playerStates.OrderByDescending(p => p.lives).First();
                    SendGameEndMessage(finalWinner.playerName); 
                    Console.WriteLine("GAME FINISHED, WINNER: " + finalWinner.playerName);
                    Environment.Exit(0);
                    break;
                }

                pauseEvent.Wait();
                if (i == 5)
                {
                    foreach (var player in _playerStates.Where(p => p.lives < 1))
                    {
                        if (player.suspended == 0)
                        {
                            RevivePlayer(player);
                            Console.WriteLine("REVIVE: revived " + player.playerName);
                        }
                    }
                }
                SendGameStateMessage(Rounds);
            }
        }
        Console.WriteLine("Game finished");
        var winner = _playerStates.OrderByDescending(p => p.reachedCheckpoints).First();
        SendGameEndMessage(winner.playerName); 
        Environment.Exit(0);
        //TODO: close connections and quit program
    }

    private static bool GameIsOver()
    {
        if (_playerStates.Any(p => p.reachedCheckpoints == GameBoard.NumberOfCheckPoints))
        {
            return true;
        }
        return false;
    }

    private static void RevivePlayer(PlayerState deadPlayer)
    { 
        var spawnPos = new int[2];
        var spawnDir = GameBoard.Field(deadPlayer.spawnPosition).Direction;
        // var spawnDir = GameBoard.Tiles[deadPlayer.spawnPosition[0], deadPlayer.spawnPosition[1]].Direction;
        if (GameBoard.Field(deadPlayer.spawnPosition).HasPlayer())
        {
            foreach (var player in _playerStates)
            {
                if (!GameBoard.Tiles[player.spawnPosition[0], player.spawnPosition[1]].HasPlayer())
                {
                    spawnPos[0] = player.spawnPosition[0];
                    spawnPos[1] = player.spawnPosition[1];
                    spawnDir = GameBoard.Tiles[player.spawnPosition[0], player.spawnPosition[1]].Direction;
                    break;
                }
            } 
        }
        else
        {
            spawnPos[0] = deadPlayer.spawnPosition[0];
            spawnPos[1] = deadPlayer.spawnPosition[1];
        }
        deadPlayer.lives = 3;
        deadPlayer.lembasCount = GameConfig.StartLembas;
        deadPlayer.currentPosition = spawnPos;
        deadPlayer.direction = spawnDir;
        GameBoard.SetPlayer(deadPlayer, spawnPos);
        // GameBoard.Tiles[spawnPos[0], spawnPos[1]].Player = deadPlayer;
        _playerClients.Find(p => p.Name == deadPlayer.playerName)!.CardDeck = ResetDeck();
    }
    private static String GetName(Guid sockedID)
    {
        String name = "";
        foreach (var playerClient in _playerClients)
        {
            if (playerClient.ReconnectID.Equals(pausePlayerReconnectID))
            {
                name = playerClient.Name;
            }
        }

        return name;
    }

    private static List<PlayerState> SetturnOrder()
    {
       // Console.WriteLine("#--DEBUG: SETTING TURN ORDER");
       var eye = GameBoard.Eye;
       var playerDistances = new Dictionary<PlayerState, int>();
        
       // set dead/suspended players turnOrder to 0
       foreach (var player in _playerStates)
       {
           if (player.lives < 1 )
           {
               player.turnOrder = 0;
               continue;
           }
           // Get manhattan distance for sauron's eye for each player
           var position = player.currentPosition;
           var distance = Math.Abs(eye[0] - position[0]) + Math.Abs(eye[1] - position[1]);
           // Console.Write("\n" + "----Player: " + player.playerName);
           // Console.Write(" Distance: " + distance);
           playerDistances.Add(player, distance);
       }
       
       var sortedDistances = playerDistances.OrderBy(s => s.Value).ToList();
       // Die finale Liste, in der die Spieler endgültig gespeichert werden
       var finalList = new List<PlayerState>();
       
       // Iterate through the sorted list of players and their distance
       for (int i = 0; i < sortedDistances.Count;)
       {
           // temp list for players with the same distance
           var duplicateList = new List<PlayerState>() { sortedDistances[i].Key };
       
           var j = i + 1;
           
           // add all players with same distance
           while (j < sortedDistances.Count && sortedDistances[j].Value == sortedDistances[i].Value)
           {
               duplicateList.Add(sortedDistances[j].Key);
               j++;
           }

           // Console.WriteLine();
           // Console.WriteLine(" Duplicate list for distance " + sortedDistances[i].Value);
           // Wende die Funktion 'getOrder' auf die Liste gleicheDistanzListe an
           
           // one entry in duplicateList -> no duplicates 
           if (duplicateList.Count == 1)
           {
               // Console.WriteLine(" no duplicates for distance " + sortedDistances[i].Value);
              finalList.Add(duplicateList.First());
              i++;
              duplicateList.First().turnOrder = i;
              continue;
           }
           
           // Get all fields with current distance to saurons eye
           var targetFields = GetFieldsWithDistance(sortedDistances[i].Value);
           var k = i;
           foreach (var targetField in targetFields)
           {
               foreach (var player in duplicateList)
               {
                   if (Enumerable.SequenceEqual(targetField, player.currentPosition))
                   {
                       finalList.Add(player);
                       k++;
                       player.turnOrder = k;
                   }
               }
           }
           // Set i = j to get the next player with a different distance
           i = j;
       }
       
       // Console.Write("\n Final Order: ");
       foreach(var spieler in finalList)
       {
           Console.Write($"{spieler.turnOrder}. {spieler.playerName} [{spieler.currentPosition[0]},{spieler.currentPosition[1]}] | ");
       }
       Console.WriteLine();

       return finalList;
    }
    
    private static List<int[]> GetFieldsWithDistance(int distance){
         var eye = GameBoard.Eye;
         var eyeDirection = GameBoard.EyeDirection;
         var targetFields = new List<int[]>();
         // Console.WriteLine("EYE: [" + eye[0] + "," + eye[1] + "]" + " "); 
                // Iterate once for every direction
                for (int i = 0; i < 4; i++)
                {
                    var targetField = new int[2];
                    targetField[0] = eye[0];
                    targetField[1] = eye[1];
                    switch (eyeDirection)
                    {
                        case directionEnum.NORTH:
                            targetField[1] = eye[1] - distance;
                            for (int d = 0; d < distance; d++)
                            {
                                targetFields.Add(new int[]{targetField[0], targetField[1]});
                                targetField[0]++;
                                targetField[1]++;
                            }
                            break;
                        case directionEnum.EAST:
                            targetField[0] = eye[0] + distance;
                            for (int d = 0; d < distance; d++)
                            {
                                targetFields.Add(new int[]{targetField[0], targetField[1]});
                                targetField[0]--;
                                targetField[1]++;
                            }
                            break;
                        case directionEnum.SOUTH:
                            targetField[1] = eye[1] + distance;
                            for (int d = 0; d < distance; d++)
                            {
                                targetFields.Add(new int[]{targetField[0], targetField[1]});
                                targetField[0]--;
                                targetField[1]--;
                            }
                            break;
                        case directionEnum.WEST:
                            targetField[0] = eye[0] - distance;
                            for (int d = 0; d < distance; d++)
                            {
                                targetFields.Add(new int[]{targetField[0], targetField[1]});
                                targetField[0]++;
                                targetField[1]--;
                            }
                            break;
                    }
                    eyeDirection = (directionEnum)(((int)eyeDirection + 1) % 4);
                }
                 
                // Console.Write("\n Target Fields for distance " + distance);
                foreach (var field in targetFields)
                {
                   // Console.Write("[" + field[0] + "," + field[1] + "]" + " "); 
                }
                // Console.WriteLine();
                return targetFields;
    }

    //Checks if user can collect the checkpoints, if he has 0 -> he can collect checkpoint with index 0 etc.
    public static void CheckCheckpoints()
    {
        foreach (var player in _playerStates)
        {
            if(player.lives < 1) continue;
            if(player.suspended < 0) continue;
            int ch = player.reachedCheckpoints;
            var checkX = GameBoard.checkPoints[ch,0];
            var checkY = GameBoard.checkPoints[ch,1];
            if (GameBoard.Tiles[player.currentPosition[0],player.currentPosition[1]].TileType == (tileEnum.CHECK_POINT))
            {
                if (player.currentPosition[0] == checkX && player.currentPosition[1] == checkY)
                {
                    player.reachedCheckpoints++;
                }   
            }
        }
    }
    
    //Checks if user has won the Game
    public static bool CheckWin()
    {
        foreach (var player in _playerStates)
        {
            if (player.reachedCheckpoints == GameBoard.NumberOfCheckPoints)
            {
                SendGameEndMessage(player.playerName);
                return true;
            }
        }

        return false;
    }

    // Set a players ready status to given value, send out PARTICIPANTS_INFO message if status has changed
    public static void PlayerReady(Guid readyID, bool ready)
    {
        // Console.WriteLine("PLAYERREADY CALLED");
        // Console.WriteLine("READY MESSAGE");
        // Console.WriteLine(readyID.ToString());
        var player = _playerClients.FirstOrDefault(p => p.ReconnectID == readyID);
        // Console.WriteLine("PLAYERREADY CALLED");
        // Console.WriteLine(player.Name);
        if (player.IsReady == ready) return;
        player.IsReady = ready;
        if (ready)
        {
            Console.WriteLine(player.Name + " is ready");
        }
        else
        {
            Console.WriteLine(player.Name + " not ready");
        }
        SendParticipantsInfo();
    }

    // Create a list of all active players to send out Character Offers to
    private static void SendCharacterOffers()
    {
        var playerReconnectIDs = _playerClients.Where(c => c.IsActive).Select(c => c.ReconnectID).ToList();
        MessageParser.SendCharacterOffers(playerReconnectIDs);
    }
    
    // Create a list of all active players to send out Pause Message to
    private static void SendPauseMessage(String playerName, bool paused)
    {
        var playerReconnectIDs = _playerClients.Where(c => c.IsActive).Select(c => c.ReconnectID).ToList();
        MessageParser.SendPausedMessage(playerReconnectIDs, playerName, paused);
    }
    
    public static void PauseGame(Guid pausePlayerID, bool paused)
    {
        pausePlayer = _playerClients.First(p => p.ReconnectID == pausePlayerID);
        IsPaused = paused;
    }

    // Select a specified character for a player
    public static void CharacterChoice(Guid playerReconnectID, characterEnum characterChoice)
    {
        var client = _playerClients.Find(p => p.ReconnectID == playerReconnectID);
        client.CardDeck = ResetDeck();
        
        // Console.WriteLine(_playerStates.Count);
        var player = new PlayerState(client.Name,  SpawnPoints[_playerStates.Count], SpawnPoints[_playerStates.Count], SpawnPointDirections[_playerStates.Count], characterChoice, GameConfig.StartLembas);
        _playerStates.Add(player);
        // GameBoard.Tiles[player.spawnPosition[0], player.spawnPosition[1]].Player = player;
        GameBoard.SetPlayer(player, player.spawnPosition);
        _playerClients.First(p => p.ReconnectID == playerReconnectID).ChoseCharacter = true;
        
    }

    // Create a list of all players that haven't selected a character yet and select one of the two characters they were offered for them
    private static void AutofillCharacters()
    {
        var playerReconnectIDs = _playerClients.Where(c => !c.ChoseCharacter).Select(c => c.ReconnectID).ToList();
        foreach (var playerReconnectID in playerReconnectIDs)
        {
            var character = MessageParser.AutofillCharacters(playerReconnectID);
            CharacterChoice(playerReconnectID, character);
        }
    }
    
    private static void SendGameStartMessage()
    {
        //TODO: Create List of ALL client ReconnectIDS and pass it to the messagebuilder

        var clientReconnectIDs = _playerClients.Select(p => p.ReconnectID).ToArray();
        clientReconnectIDs.Concat(_spectatorClients.Select(s => s.ReconnectID).ToArray()).ToArray();

        MessageBuilder.GameStartMessage(clientReconnectIDs);
    }
     private static void SendGameStateMessage(int round)
     {
         //TODO: Create List of ALL client ReconnectIDS and pass it to the messagebuilder
 
         var clientReconnectIDs = _playerClients.Select(p => p.ReconnectID).ToArray();
         clientReconnectIDs.Concat(_spectatorClients.Select(s => s.ReconnectID).ToArray()).ToArray();
 
         MessageBuilder.GameStateMessage(clientReconnectIDs, _playerStates, GameBoard.LembasFields, round);
     }
     
    private static void SendGameEndMessage(string winner)
    {
        //TODO: Create List of ALL client ReconnectIDS and pass it to the messagebuilder

        var clientReconnectIDs = _playerClients.Select(p => p.ReconnectID).ToArray();
        clientReconnectIDs.Concat(_spectatorClients.Select(s => s.ReconnectID).ToArray()).ToArray();

        MessageBuilder.GameEndMessage(clientReconnectIDs, _playerStates, winner);
    }

    // create lists of players and pass them to build a new PARTICIPANTS_INFO message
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

    private static void SendRoundStart()
    {
        var playerReconnectIDs = _playerClients.Select(p => p.ReconnectID).ToArray();
        MessageBuilder.buildRoundStartMessage(playerReconnectIDs, _playerStates);
    }

    // helper task to check if every player has selected a character
    private static async Task AllCharactersLocked()
    {
        while (_playerClients.Where(p => p.IsActive).Any(p => !p.ChoseCharacter))
        {
            await Task.Delay(100);
        }
    }
    private static async Task AllCardsLocked()
    {
        while (_playerClients.Where(p => p.IsActive).Any(p => !p.ChoseCards))
        {
            await Task.Delay(100);
        }
    }
    public static void SendCardOffers()
    {
        MessageParser.ResetCardOffers();
        foreach (var player in _playerClients)
        {
            var playerState = _playerStates.First(p => p.playerName == player.Name);
            playerState.playedCards = new List<cardEnum>();
            if (playerState.lives < 1) continue;
            var cardAmount = 6 + playerState.lives;
            var cardOffer = new List<cardEnum>();
            player.ChoseCards = false;

            for (var i = 0; i < cardAmount; i++)
            {
                if (player.CardDeck.Count == 0)
                {
                    player.CardDeck = ResetDeck();
                    Console.WriteLine("Shuffling deck for player " + playerState.playerName);
                    if (i == 0 ) break;
                    foreach (var addedCard in cardOffer)
                    {
                        player.CardDeck.Remove(addedCard);
                    }
                }
                var card = player.CardDeck[0];
                cardOffer.Add(card);
                player.CardDeck.Remove(card);
            }
            // Console.WriteLine("Sending card offer to " + playerState.playerName);
            MessageParser.SendCardOffer(player.ReconnectID, cardOffer);
        }
    }
        
    public static void CardChoice(Guid playerReconnectID, List<cardEnum> cardChoice)
    {
        var name = _playerClients.First(p => p.ReconnectID == playerReconnectID).Name;
        _playerClients.First(p => p.ReconnectID == playerReconnectID).CardChoice = cardChoice;
        _playerClients.First(p => p.ReconnectID == playerReconnectID).ChoseCards = true;
    }
    
    private static void AutofillCards()
    {
        var playerReconnectIDs = _playerClients.Where(c => !c.ChoseCards).Select(c => c.ReconnectID).ToList();
        foreach (var playerReconnectID in playerReconnectIDs)
        {
            var name = _playerClients.First(p => p.ReconnectID == playerReconnectID).Name;
            var cardChoice = MessageParser.AutofillCards(playerReconnectID);
            _playerClients.First(p => p.ReconnectID == playerReconnectID).CardChoice = cardChoice;
            _playerClients.First(p => p.ReconnectID == playerReconnectID).ChoseCards = true;
        }
    }

    public static List<cardEnum> ResetDeck()
    {
         var defaultDeck = new List<cardEnum>
            {
                cardEnum.MOVE_3, cardEnum.MOVE_2, cardEnum.MOVE_2, cardEnum.MOVE_2, cardEnum.MOVE_1, cardEnum.MOVE_1,
                cardEnum.MOVE_1, cardEnum.MOVE_1, cardEnum.MOVE_1, cardEnum.MOVE_BACK, cardEnum.RIGHT_TURN,
                cardEnum.RIGHT_TURN, cardEnum.RIGHT_TURN, cardEnum.LEFT_TURN, cardEnum.LEFT_TURN, cardEnum.LEFT_TURN,
                cardEnum.AGAIN, cardEnum.AGAIN,
                cardEnum.LEMBAS
            };
         var shuffledDeck = defaultDeck.OrderBy(x => Guid.NewGuid()).ToList();
         return shuffledDeck;
    }
}


public enum GamePhase
{
    Lobby,
    CharSelect,
    CardPhase,
    Round
}

