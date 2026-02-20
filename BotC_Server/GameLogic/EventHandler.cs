using System.Numerics;
using BotC_Server.Assets.Enumerations;
using BotC_Server.GameLogic.Entities.Gameboard;
using BotC_Server.Handlers.Gameboard;
using BotC_Server.Network.Messages;
using Microsoft.AspNetCore.StaticFiles.Infrastructure;

namespace BotC_Server.Handlers;

public class EventHandler
{
    public static List<PlayerState> _players;
    private static GameState _gameState;
    private static GameConfig _gameConfig;
    private static GameBoard _gameBoard;
    private static bool[,] _isPlayerOnTile;   // If a player is dead, he won't be tracked in this array

    public static void Configure(GameConfig gameConfig, GameBoard gameBoard, List<PlayerState> playerStates)
    {
//        _gameState = gameState;
        _gameConfig = gameConfig;
        _gameBoard = gameBoard;
        _players = playerStates;
        
        _isPlayerOnTile = new bool[_gameBoard.Width, _gameBoard.Height];
    }
//---------------------------------------------------------------------------------------------------------------------- 
//                                                  EVENT METHODS
//---------------------------------------------------------------------------------------------------------------------- 
    //Manages every playable Card
    public static void CardEvent(PlayerState player, cardEnum card)
    {
        //Every Card choice calls the matching function
        if (player.lives > 0)
        {
            // List of playerStates for CardEvent message
            var playerStateList = new List<PlayerState[]>();
            var boardStateList = new List<LembasField[]>();
            
            //   
            PlayCard(player, card, playerStateList, boardStateList);
            
            // Add played Card to end of PlayedCard List
            player.playedCards.Add(card); 
            
            Thread.Sleep(TimeSpan.FromMilliseconds(_gameConfig.ServerIngameDelay));
            MessageBuilder.buildCardEventMessage(player.playerName, card, playerStateList, boardStateList);
            
        }
    }

    public static void PlayCard(PlayerState player, cardEnum card, List<PlayerState[]> playerStateList, List<LembasField[]> boardStateList)
    {
            switch (card)
            {
                case cardEnum.MOVE_1:
                    MovePlayer(player, player.direction);
                    break;
                
                case cardEnum.MOVE_2:
                    MovePlayer(player, player.direction);
                    playerStateList.Add(FormatPlayerStates());   
                    boardStateList.Add(_gameBoard.LembasFields);
                    if (player.lives > 0) MovePlayer(player, player.direction);
                    break;
                
                case cardEnum.MOVE_3:
                    MovePlayer(player, player.direction);
                    playerStateList.Add(FormatPlayerStates());
                    if (_gameBoard != null)
                    {
                        boardStateList.Add(_gameBoard.LembasFields);
                        if (player.lives > 0)
                        {
                            MovePlayer(player, player.direction);
                            playerStateList.Add(FormatPlayerStates());
                            boardStateList.Add(_gameBoard.LembasFields);
                        }
                    }

                    if (player.lives > 0) MovePlayer(player, player.direction);
                    break;

                case cardEnum.MOVE_BACK:
                    MovePlayerBack(player);
                    break;

                case cardEnum.U_TURN:
                    TurnPlayer(player, 1);
                    TurnPlayer(player, 1);
                    break;

                case cardEnum.LEFT_TURN:
                    TurnPlayer(player, -1);
                    break;

                case cardEnum.RIGHT_TURN:
                    TurnPlayer(player, 1);
                    break;

                case cardEnum.LEMBAS:
                    player.lembasCount++;
                    break;

                case cardEnum.AGAIN:
                    if (player.playedCards.Any())
                    {
                        if (player.playedCards.Last() == cardEnum.AGAIN)
                        {
                            break;
                        }
                        PlayCard(player, player.playedCards.Last(), playerStateList, boardStateList);
                    }
                    break;
            }
            playerStateList.Add(FormatPlayerStates());
            boardStateList.Add(_gameBoard.LembasFields);
    }
 
    //If a player steps on a Lemba Tile he collects them
    public static void CollectLembaIfPossible(PlayerState player, int[] position)
    {
        Tile field = _gameBoard.Tiles[position[0], position[1]];
        int lembas; 
        if (field.TileType.Equals(tileEnum.LEMBAS))
        {
            if (field.Number > 0)
            {
                player.lembasCount++;
                _gameBoard.UpdateLembas(position[0], position[1]);
            }

        }
    }

//---------------------------------------------------------------------------------------------------------------------- 
//                                                 CARD EVENTS
//---------------------------------------------------------------------------------------------------------------------- 
    private static bool MovePlayer(PlayerState player, directionEnum direction)
    {
        var newPosition = NextField(player.currentPosition, direction);
        Console.Write("\nAttempting move: " + player.playerName + " [" + player.currentPosition[0] + "," + player.currentPosition[1] + "] -> [" + newPosition[0] + "," + newPosition[1] + "]: ");
        
        // targetField blocked by wall?
        if (_gameBoard.HasWall(player.currentPosition, newPosition))
        {
            Console.Write("FAILED: blocked by wall");
            return false;
        }
        
        // targetField out of bounds?
        if (newPosition[0] < 0 ||_gameBoard.Width <= newPosition[0] || newPosition[1] < 0 || _gameBoard.Height <= newPosition[1] || _gameBoard.Field(newPosition).TileType == tileEnum.HOLE)
        {
            Console.Write("Target field was out of bounds/hole");
            // _gameBoard.RemovePlayer(player.currentPosition);
            PlayerDeath(player);
            player.currentPosition = newPosition;
            return true;
        }
        
        // targetField blocked by Eye?
        if (_gameBoard.Field(newPosition).TileType == tileEnum.EYE)
        {
            Console.Write("FAILED: blocked by eye");
            return false;
        }
        
        // Console.WriteLine("Target field not blocked by obstacles, checking for player");
        if (_gameBoard.Field(newPosition).HasPlayer())
        {
            Console.Write("occupied by player " + _gameBoard.Field(newPosition).Player.playerName);
            // Recursive function call returns false -> player couldn't be moved
            if (!MovePlayer(_gameBoard.Field(newPosition).Player, direction))
            {
                Console.Write("FAILED: blocked by player " + _gameBoard.Field(newPosition).Player.playerName);
                return false;
            } 
        }
        
        Console.Write("SUCCESS ");
        _gameBoard.MovePlayer(player.currentPosition, newPosition);
        player.currentPosition = newPosition;
        if (_gameBoard.Field(newPosition).TileType == tileEnum.LEMBAS)
        {
            CollectLembaIfPossible(player, newPosition);
        }
        return true;
    }
    
    // Calls MovePlayer() Method with inverted direction
    private static void MovePlayerBack(PlayerState player)
    {
        var switchDirection = ((int)player.direction + 2) % 4;
        MovePlayer(player, (directionEnum)switchDirection); 
    }
    
    // Turns player by inverting current direction
    private static void TurnPlayer(PlayerState player, int rotation)
    {
       var newDirection = ((int)player.direction + rotation +4) % 4;
       player.direction = (directionEnum)newDirection;
    }
    
//---------------------------------------------------------------------------------------------------------------------- 
//                                                 SHOT EVENT 
//---------------------------------------------------------------------------------------------------------------------- 
    
    // Checks player lembas in turn order, looks for possible target if player has enough lembas
    public static void ShotEvent(List<PlayerState> turnOrder)
    {
        foreach (var player in turnOrder)
        {
            if (player.lives <= 0 || player.lembasCount < _gameConfig.ShotLembas) continue;
            Console.WriteLine("\n" + player.playerName + ": [" + player.currentPosition[0] + "," + player.currentPosition[1] + "] " + player.direction + " HP: " + player.lives + " L: " + player.lembasCount + " | ");
            var target = Aim3(player);
            if (target == player) continue;
            Console.WriteLine("SHOT EVENT: " + player.playerName + " shot " + target.playerName);
            DamagePlayer(player, target);
        } 
    }
    
    // Checks each tile in player direction, exits if target field is OOB, blocked by wall/eye or contains a target
    private static PlayerState Aim3(PlayerState player)
    {
        var target = player;
        // Console.Write("target: " + target.PlayerName);
        var direction = player.direction;
        var currentPosition = new int[] { player.currentPosition[0], player.currentPosition[1] };
        Console.Write("\ncurrentPosition: [" + currentPosition[0] + "," + currentPosition[1] + "]->");

        while (true)
        {
            var nextPosition = GetNextField(currentPosition, direction);
            if (nextPosition[0] < 0 || _gameBoard.Width <= nextPosition[0] || nextPosition[1] < 0 || _gameBoard.Height <= nextPosition[1]) break;
            Console.Write("[" + nextPosition[0] + "," + nextPosition[1] +"]->");

            if (_gameBoard.HasWall(currentPosition, nextPosition))
            {
                Console.Write("blocked by wall");
                break;
            }

            if (_gameBoard.Field(nextPosition).TileType == tileEnum.EYE)
            {
                Console.Write("blocked by eye");
                break;
            }
            if (_gameBoard.Field(nextPosition).HasPlayer())
            {
                if (_gameBoard.Field(nextPosition).Player.lives > 0) target = _gameBoard.Field(nextPosition).Player;
                Console.Write("found target: " + _gameBoard.Field(nextPosition).Player.playerName);
                break;
            }
            currentPosition = NextField(currentPosition, direction);
        }
        return target;
    }

    private static void DamagePlayer(PlayerState player, PlayerState playerTarget)
    {
        // If Player got shot, he can use one less Card
        Console.WriteLine("SHOT EVENT: " + player.playerName + " shot " + playerTarget.playerName);
        playerTarget.lives--;
        player.lembasCount -= _gameConfig.ShotLembas;
        if (playerTarget.lives == 0) PlayerDeath(playerTarget);
        Thread.Sleep(TimeSpan.FromMilliseconds(_gameConfig.ServerIngameDelay));
        MessageBuilder.buildShotEventMessage(player.playerName, playerTarget.playerName, _players);
    }
//---------------------------------------------------------------------------------------------------------------------- 
//                                                 RIVER EVENT 
//---------------------------------------------------------------------------------------------------------------------- 
    public static void RiverEvent(List<PlayerState> turnOrder)
    {
        // in turn order: checking for players on river fields
        // Console.WriteLine("DEBUG RiverEvent");
        foreach (var player in turnOrder)
        {
            if (player.lives < 1) continue; 
            // Console.WriteLine("\nchecking player " + player.playerName);
            var position = player.currentPosition;
            // Console.Write(" position: " + position[0] + "," + position[1]); 
            var positionTile = _gameBoard.Field(position);
            
            var playerStateList = new List<PlayerState[]>();
            var boardStateList = new List<LembasField[]>();
            
            Console.Write(" checking for river tile "); 
            if (positionTile.TileType == tileEnum.RIVER)
            {
                Console.WriteLine(player.playerName + " standing on river");
                // found player on river field
                
                for (int i = 0; i < _gameConfig.RiverMoveCount; i++)
                {
                    MovePlayerOnRiver(player, positionTile.Direction, playerStateList, boardStateList);
                    if (_gameBoard.Field(player.currentPosition).TileType != tileEnum.RIVER)
                    {
                        // stop if player left river
                        break;
                    }
                }
            } 
        }
    }

    public static bool MovePlayerOnRiver(PlayerState player, directionEnum direction, List<PlayerState[]> playerStatesList, List<LembasField[]> boardStateList)
    {
        var position = player.currentPosition;
        var positionTile = _gameBoard.Field(position);
        var newPosition = NextField(player.currentPosition, player.direction);
        var newPositionTile = _gameBoard.Field(newPosition);
        
        // Check for obstacles
        Console.WriteLine("Checking walls");
        if (_gameBoard.HasWall(position, newPosition)) return false;
        Console.Write(" checking for eye");
        if (_gameBoard.Field(position).TileType == tileEnum.EYE) return false;
        Console.Write(" checking OOB");
        if (newPosition[0] < 0 || _gameBoard.Width <= newPosition[0] || newPosition[1] < 0 || _gameBoard.Height <= newPosition[1])
        {
            Console.Write(" -> OOB");
            PlayerDeath(player);
            player.currentPosition = newPosition;
            return true;
        }

        Console.Write(" checking for other player");
        //Check for other player
        if (newPositionTile.HasPlayer())
        {
            
            Console.Write(" -> other player found");
            // use regular MovePlayer if other player is standing on land
            if (newPositionTile.TileType != tileEnum.RIVER)
            {
                // Recursive function call returns false -> player couldn't be moved
                if (!MovePlayer(newPositionTile.Player, positionTile.Direction)) return false;
            }

            if (!MovePlayerOnRiver(newPositionTile.Player, newPositionTile.Direction, playerStatesList, boardStateList)) return false;
        }

        Console.Write(" -> other player moved");
        // recursive call returned true -> player on target tile has been moved -> move player
        _gameBoard.MovePlayer(position, newPosition);
        if (newPositionTile.TileType == tileEnum.RIVER)
        {
            // new River Tile flows in different direction -> change character direction
            if (newPositionTile.Direction != positionTile.Direction)
            {
                player.direction = newPositionTile.Direction;
            }
        }
        playerStatesList.Add(_players.ToArray());   
        boardStateList.Add(_gameBoard.LembasFields);
        player.currentPosition = newPosition;
        MessageBuilder.RiverEventMessage(player.playerName, playerStatesList, boardStateList);
        return true;
    }

//---------------------------------------------------------------------------------------------------------------------- 
//                                                 EAGLE EVENT 
//---------------------------------------------------------------------------------------------------------------------- 
    
    public static void EagleEvent(List<PlayerState> turnOrder)
    {
        foreach (var player in turnOrder)
        {
            Console.WriteLine("checking player " + player.playerName);
            if(player.lives < 1) continue;
            if (_gameBoard.Field(player.currentPosition).TileType == tileEnum.EAGLE)
            {
                Console.WriteLine("EAGLE EVENT: " + player.playerName + " on Eagle Field");
                foreach (var eagleField in _gameBoard.EagleFields)
                {
                    if (!_gameBoard.Tiles[eagleField[0], eagleField[1]].HasPlayer())
                    {
                        Console.WriteLine("EAGLE EVENT: " + player.playerName + " was moved to [" + eagleField[0] + "," + eagleField[1] + "]");
                        _gameBoard.MovePlayer(player.currentPosition, eagleField);
                        player.currentPosition = eagleField;
                        Thread.Sleep(TimeSpan.FromMilliseconds(_gameConfig.ServerIngameDelay));
                        MessageBuilder.EagleEventMessage(player.playerName, _players);
                        break;
                    } 
                }
            } 
        } 
    }
//---------------------------------------------------------------------------------------------------------------------- 
//                                                 HELPERS 
//---------------------------------------------------------------------------------------------------------------------- 
    private static int[] DirectionHelper(directionEnum direction)
    {
        var position = new int[] { 0, 0};
        switch (direction)
        {
            case directionEnum.NORTH:
                position[1]--;
                break;
            case directionEnum.EAST:
                position[0]++;
                break;
            case directionEnum.SOUTH:
                position[1]++;
                break;
            case directionEnum.WEST:
                position[0]--;
                break;
        }
        return position;
    }

    private static PlayerState[] FormatPlayerStates()
    {
        var array = new PlayerState[_players.Count];
        for (int i = 0; i < _players.Count; i++)
        {
            array[i] = new PlayerState(_players[i]);
        }

        return array;
    }
    
    private static int[] NextField(int[] position, directionEnum direction)
    {
        var newPosition = new int[2];
        var next = DirectionHelper(direction);
        newPosition[0] = position[0] + next[0];
        newPosition[1] = position[1] + next[1];
        return newPosition;
    }
    
    public static void PlayerDeath(PlayerState player)
    {
           player.lives = 0;
           player.suspended = _gameConfig.ReviveRounds;
           player.turnOrder = 0;
           _gameBoard.RemovePlayer(player.currentPosition);
    }
    
//---------------------------------------------------------------------------------------------------------------------- 
//                                                   OTHER METHODS
//---------------------------------------------------------------------------------------------------------------------- 

    //Manages player turn order
    public static void EyeOfSauronRadar()
    {
        int r = 1;
        int[] scannerPos = new int[2];
        // int[] eye = new int[]{0, 0};
        var eye = _gameBoard.Eye;
        
        while (playerSearchList.Count < _players.Count) 
        {
            // Starting Position
            scannerPos[0] = eye[0];
            scannerPos[1] = eye[1] - r;
            
            Scan(scannerPos);
            
            // Iterate clockwise
            for (int i = 0; i < 4; i++)
            {
                do
                {
                    switch (i)
                    {
                        case 0:
                            scannerPos[0]++;
                            scannerPos[1]++;
                            break;
                        case 1:
                            scannerPos[0]--;
                            scannerPos[1]++;
                            break;
                        case 2:
                            scannerPos[0]--;
                            scannerPos[1]--;
                            break;
                        case 3:
                            scannerPos[0]++;
                            scannerPos[1]--;
                            break;
                    }

                    if (scannerPos[0] == eye[0] && scannerPos[1] == eye[1] - r) { break;}
                    
                    Scan(scannerPos);
                } while (scannerPos[0] != eye[0] && scannerPos[1] != eye[1]);
            }
            r++;
        }

        _players = playerSearchList;
    }
    
    //Manages Dead players being respawned
    public static void RevivePlayer(PlayerState player)
    {  
        // Search for free spawn
        var spawnPos = new int[]{player.spawnPosition[0], player.spawnPosition[1]};
        // UpdateIsPlayerOnTile();
        if (_isPlayerOnTile[spawnPos[0], spawnPos[1]])
        {
            var playerList = _players.ToList();
            var shuffledPlayerList = new List<PlayerState>();

            var random = new Random();

            playerList.Remove(player);
            while (playerList.Any())
            {
                var randIndex = random.Next(0, playerList.Count);
                shuffledPlayerList = shuffledPlayerList.Prepend(playerList[randIndex]).ToList();
                playerList.Remove(shuffledPlayerList[0]);
            }
            
            shuffledPlayerList.ForEach(playerState =>
            {
                var sp = new int[] { playerState.spawnPosition[0], playerState.spawnPosition[1] };
                if (!_isPlayerOnTile[sp[0], sp[1]])
                {
                    spawnPos = new int[] { sp[0], sp[1] };
                }
            });
        }
        
        // Set Player to default settings
        player.lives = 3;
        player.lembasCount = _gameConfig.StartLembas;
        player.currentPosition = spawnPos;
        player.direction = _gameBoard.Tiles[spawnPos[0], spawnPos[1]].Direction;
        // TODO: Give Player all 9 cards and shuffle all 20 cards and put them on his deck
    }
    
//---------------------------------------------------------------------------------------------------------------------- 
//                                                 OUTSOURCED METHODS
//---------------------------------------------------------------------------------------------------------------------- 
    //Method for EyeOfSauron, helps with player turn order
    private static List<PlayerState> playerSearchList = new List<PlayerState>();
    private static void Scan(int[] scannerPos)
    {
        Console.WriteLine("---DEBUG: EVENTHANDLER scan start");
        UpdateIsPlayerOnTile();
        try
        {
            if (_isPlayerOnTile[scannerPos[0], scannerPos[1]])
            {
                var foundPlayer = _players.Find(player => player.currentPosition[0] == scannerPos[0] && player.currentPosition[1] == scannerPos[1]);

                if (foundPlayer != null)
                {
                    playerSearchList.Add(foundPlayer);
                    foundPlayer.turnOrder = playerSearchList.Count;
                }
            }
        }catch(IndexOutOfRangeException e){}
        Console.WriteLine("---DEBUG: EVENTHANDLER scan finish");
    }
    //Creates an bool array of all Tiles if it is occupied or not 
    private static void UpdateIsPlayerOnTile()
    {

        foreach (PlayerState player in _players)
        {
            // Check if player is dead/suspended
            if (player.lives > 0)
            {
                int x = player.currentPosition[0];
                int y = player.currentPosition[1];
                _isPlayerOnTile[x, y] = true;
            }
        }   
        
    }

    //Tells the next Tile in certain direction
    private static int[] GetNextField(int[] playerPos, directionEnum direction)
    {
        var curField = new int[2]{playerPos[0], playerPos[1]};
        
        switch (direction)
        {
            case directionEnum.NORTH:
                curField[1]--;
                break;
            
            case directionEnum.EAST:
                curField[0]++;
                break;
            
            case directionEnum.SOUTH:
                curField[1]++;
                break;
            
            case directionEnum.WEST:
                curField[0]--;
                break;
        }
        return curField;
    }

   } 
 