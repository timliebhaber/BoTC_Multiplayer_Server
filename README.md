# Battle of the Centerländ - Game Server

A multiplayer game server for **Battle of the Centerländ**, a Lord of the Rings-themed tactical board game. Built with **C#** and **ASP.NET Core**, containerized with [Docker](https://www.docker.com/).

---

## Core Features

### Game Mechanics

- **Card-based movement system** - Players use movement cards (Move 1/2/3, Move Back, Turns, Lembas, Again)
- **Turn order via Eye of Sauron** - Player order determined by Manhattan distance to Sauron's Eye
- **Shooting mechanic** - Spend Lembas to shoot other players in your line of sight
- **Checkpoint racing** - First player to reach all checkpoints wins

### Board Elements

- **Rivers** - Push players in the flow direction
- **Eagle Fields** - Teleport players to another Eagle Field
- **Walls** - Block movement and shots
- **Lembas Fields** - Collect Lembas for shooting
- **Holes** - Instant death for players who fall in

### Multiplayer

- **Real-time WebSocket communication**
- **Lobby system** with ready-up functionality
- **Spectator support**
- **Pause/Resume** during gameplay
- **Player reconnection** handling
- **AI player support**

### Game Flow

1. **Lobby Phase** - Players join and ready up
2. **Character Selection** - Choose from offered characters (with timeout auto-select)
3. **Card Phase** - Select 5 cards from your hand (with timeout auto-select)
4. **Round Phase** - Execute cards in turn order, then resolve shots, rivers, and eagles

---

## Installation

> **Note:** This is a private repository. You must be connected to the university network or VPN.

### 1. Authenticate with GitLab Registry

```bash
docker login gitlab.uni-ulm.de:5050
```

### 2. Pull the Docker Image

```bash
docker pull gitlab.uni-ulm.de:5050/softwaregrundprojekt/2022-2023/gruppenprojekt/group-21/server
```

---

## Usage

### Run the Server

```bash
docker run -p 3018:3018 \
  -e PORT=$PORT \
  -e BOARD_CONFIG=$BOARD_CONFIG \
  -e GAME_CONFIG=$GAME_CONFIG \
  -v $BOARD_CONFIG:$BOARD_CONFIG:ro \
  -v $GAME_CONFIG:$GAME_CONFIG:ro \
  gitlab.uni-ulm.de:5050/softwaregrundprojekt/2022-2023/gruppenprojekt/group-21/server
```

### Environment Variables

| Variable       | Default                          | Description                 |
| -------------- | -------------------------------- | --------------------------- |
| `PORT`         | `3018`                           | WebSocket server port       |
| `GAME_CONFIG`  | `/var/lib/app/config/game.json`  | Path to game configuration  |
| `BOARD_CONFIG` | `/var/lib/app/config/board.json` | Path to board configuration |

---

## Configuration

### Game Config (`game.json`)

- `MaxRounds` - Maximum number of rounds
- `StartLembas` - Initial Lembas count per player
- `ShotLembas` - Lembas cost per shot
- `RiverMoveCount` - Tiles moved by river per turn
- `ReviveRounds` - Rounds before respawn after death
- `CharacterChoiceTimeout` - Time limit for character selection
- `CardSelectionTimeout` - Time limit for card selection
- `ServerIngameDelay` - Delay between game events

### Board Config (`board.json`)

- Board dimensions and tile layout
- Spawn points and directions
- Checkpoint positions
- Eye of Sauron position
- Eagle field locations
- Wall placements

---

## Project Structure

```
BotC_Server/
├── Program.cs                 # Application entry point
├── Network/
│   ├── Controllers/           # WebSocket connection handling
│   └── Handlers/              # Client & socket management
├── GameLogic/
│   ├── GameSession.cs         # Main game loop & state machine
│   ├── EventHandler.cs        # Card, shot, river & eagle events
│   ├── GameLoader.cs          # Configuration loading
│   ├── Pathfinding/           # 2D pathfinding implementation
│   └── Entities/
│       ├── Clients/           # Player & spectator clients
│       ├── Gameboard/         # Board tiles & walls
│       └── States/            # Player, board & game state
├── Messages/
│   ├── MessageBuilder.cs      # Outgoing message construction
│   ├── MessageHandler.cs      # Incoming message processing
│   └── MessageParser.cs       # Message serialization
├── Assets/
│   └── Enumerations/          # Game enums (cards, tiles, etc.)
└── Tests/                     # Unit tests
```

---

## Tech Stack

- **Runtime:** .NET / ASP.NET Core
- **Communication:** WebSockets
- **Serialization:** Newtonsoft.Json
- **Containerization:** Docker
- **Testing:** xUnit
