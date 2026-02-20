using System.Numerics;
using System;
using System.Collections;
using System.Collections.Generic;
using BotC_Server.Assets.Enumerations;
using Newtonsoft.Json.Linq;

//stores information about the players in the current game
public class PlayerState
{  
    public string playerName { get; private set; }
    public int[] currentPosition { get; set; }
    public int[] spawnPosition { get; set; }
    public directionEnum direction { get; set; }
    public characterEnum character { get; internal set; }
    public int lives { get; set; }
    public int lembasCount { get; set; }
    public int suspended { get; set; }
    public int reachedCheckpoints { get; set; }
    public List<cardEnum> playedCards { get; set; }
    public int turnOrder { get; internal set; }
    
     public PlayerState(string _playerName, int[] _spawnPosition, int[] _currentPosition, directionEnum _direction, characterEnum _character, int _lembasCount)
        {
            playerName = _playerName;
            spawnPosition = _spawnPosition;
            currentPosition = _currentPosition;
            character = _character;
            direction = _direction;
            lives = 3;
            lembasCount = _lembasCount;
            suspended = 0;
            reachedCheckpoints = 0;
            playedCards = new List<cardEnum>();
            turnOrder = 0;
        }
   
       public PlayerState(string _playerName, int[] _currentPosition, int[] _spawnPosition, directionEnum _direction, characterEnum _character, int _lives, int _lembasCount, int _suspended, int _reachedCheckpoints, List<cardEnum> _playedCards, int _turnOrder)
       {
           playerName = _playerName;
           currentPosition = _currentPosition;
           spawnPosition = _spawnPosition;
           direction = _direction;
           character = _character;
           lives = _lives;
           lembasCount = _lembasCount;
           suspended = _suspended;
           reachedCheckpoints = _reachedCheckpoints;
           playedCards = _playedCards;
           turnOrder = _turnOrder;
       }

       public PlayerState(PlayerState originial)
       {
           playerName = originial.playerName;
           currentPosition = originial.currentPosition;
           spawnPosition = originial.spawnPosition;
           direction = originial.direction;
           character = originial.character;
           lives = originial.lives;
           lembasCount = originial.lembasCount;
           suspended = originial.suspended;
           reachedCheckpoints = originial.reachedCheckpoints;
           playedCards = originial.playedCards;
           turnOrder = originial.turnOrder;
       }

}