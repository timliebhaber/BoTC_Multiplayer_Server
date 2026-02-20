
# Battle of the Centerländ - TEAM 21 - SERVER

Der Server ist in **C#** geschrieben und wird via [Docker](https://www.docker.com/) gestartet.

Das Image kann im [GitLab Container Registry](https://docs.gitlab.com/ee/user/packages/container_registry/) gefunden werden.

## Installation

Dies ist ein Privates Repo, deshalb musst du dich ins das GitLab Registry einloggen.

WICHTIG: Das funktioniert nur vom Uni Netzwerk oder dem Uni VPN!

```bash
docker login gitlab.uni-ulm.de:5050
```

Pull den Docker container mit:

```bash
docker pull gitlab.uni-ulm.de:5050/softwaregrundprojekt/2022-2023/gruppenprojekt/group-21/server
```

## Benutzung

Starte den Container mit:

```bash
docker run -p 3018:3018 -e  $PORT -e $BOARD_CONFIG -e $GAME_CONFIG -v $BOARD_CONFIG:$BOARD_CONFIG:ro -v $GAME_CONFIG:$GAME_CONFIG:ro gitlab.uni-ulm.de:5050/softwaregrundprojekt/2022-2023/gruppenprojekt/group-21/server
```
Die Umgebungsvariablen sollten die entsprechen Konfigurationen enthalten, sind diese nicht gesetzt werden die folgenden Defaults verwendet:

```bash
PORT=3018
GAME_CONFIG=/var/lib/app/config/game.json
BOARD_CONFIG=/var/lib/app/config/board.json
```

## Lizenz

[STUDIO 21](https://www.youtube.com/watch?v=aRsWk4JZa5k)
