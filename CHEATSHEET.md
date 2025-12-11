# COMMAND CHEAT SHEET

## Quick Commands Reference

### Build & Run Commands

```bash
# Build the project
dotnet build

# Start Server (default port 5000)
dotnet run server

# Start Server (custom port)
dotnet run server 8080

# Start Client (connect to localhost:5000)
dotnet run client

# Start Client (connect to specific host)
dotnet run client 192.168.1.10

# Start Client (connect to specific host:port)
dotnet run client 192.168.1.10 8080

# Use interactive script
./run.sh
```

---

## User Commands

### Login State
| Command | Description | Example |
|---------|-------------|---------|
| `LOGIN username password` | Login to existing account | `LOGIN alice pass123` |
| `REGISTER username password` | Create new account | `REGISTER bob pass456` |

### Chatting State
| Command | Description | Example |
|---------|-------------|---------|
| `!join` | Join game queue | `!join` |
| `!scores` | View leaderboard | `!scores` |
| `any text` | Send chat message | `Hello everyone!` |
| `quit` | Disconnect | `quit` |

### Playing State
| Command | Description | Example |
|---------|-------------|---------|
| `MOVE row col` | Make a move | `MOVE 0 0` |
| `!quit` | Forfeit game | `!quit` |

---

## Board Coordinates

```
  0   1   2
0 ╔═══╦═══╦═══╗
  ║   ║   ║   ║
1 ╠═══╬═══╬═══╣
  ║   ║   ║   ║
2 ╠═══╬═══╬═══╣
  ║   ║   ║   ║
  ╚═══╩═══╩═══╝
```

**Examples:**
- Top-left corner: `MOVE 0 0`
- Top-center: `MOVE 0 1`
- Top-right: `MOVE 0 2`
- Middle-left: `MOVE 1 0`
- Center: `MOVE 1 1`
- Middle-right: `MOVE 1 2`
- Bottom-left: `MOVE 2 0`
- Bottom-center: `MOVE 2 1`
- Bottom-right: `MOVE 2 2`

---

## Quick Test Scenario

### Terminal 1 - Server
```bash
cd /home/muhammad-fasih/Downloads/Game_Project/TicTacToeGame
dotnet run server
```

### Terminal 2 - Player 1
```bash
cd /home/muhammad-fasih/Downloads/Game_Project/TicTacToeGame
dotnet run client
```
```
REGISTER alice pass123
!join
MOVE 0 0
MOVE 0 1
MOVE 0 2
!scores
```

### Terminal 3 - Player 2
```bash
cd /home/muhammad-fasih/Downloads/Game_Project/TicTacToeGame
dotnet run client
```
```
REGISTER bob pass456
!join
MOVE 1 0
MOVE 1 1
!scores
```

---

## Database Commands

```bash
# View database contents (requires sqlite3)
sqlite3 TicTacToeGame.db "SELECT * FROM Users;"

# View leaderboard from database
sqlite3 TicTacToeGame.db "SELECT Username, Wins, Losses, Draws FROM Users ORDER BY Wins DESC;"

# Count users
sqlite3 TicTacToeGame.db "SELECT COUNT(*) FROM Users;"

# Delete database (reset)
rm TicTacToeGame.db
```

---

## Troubleshooting Commands

```bash
# Check .NET version
dotnet --version

# Clean build
dotnet clean

# Restore packages
dotnet restore

# Build with detailed output
dotnet build -v detailed

# Check for processes on port 5000
sudo lsof -i :5000

# Kill process on port 5000
sudo kill -9 $(sudo lsof -t -i:5000)

# Make script executable
chmod +x run.sh

# Install SQLite CLI (if needed)
sudo apt install sqlite3
```

---

## Winning Patterns

### Rows (Horizontal)
```
X | X | X    0 0, 0 1, 0 2
---+---+---
  |   |      
---+---+---
  |   |      

  |   |      
---+---+---
X | X | X    1 0, 1 1, 1 2
---+---+---
  |   |      

  |   |      
---+---+---
  |   |      
---+---+---
X | X | X    2 0, 2 1, 2 2
```

### Columns (Vertical)
```
X |   |      0 0, 1 0, 2 0
---+---+---
X |   |      
---+---+---
X |   |      

  | X |      0 1, 1 1, 2 1
---+---+---
  | X |      
---+---+---
  | X |      

  |   | X    0 2, 1 2, 2 2
---+---+---
  |   | X    
---+---+---
  |   | X    
```

### Diagonals
```
X |   |      0 0, 1 1, 2 2
---+---+---
  | X |      
---+---+---
  |   | X    

  |   | X    0 2, 1 1, 2 0
---+---+---
  | X |      
---+---+---
X |   |      
```

---

## Server Messages Reference

| Message Type | Meaning |
|--------------|---------|
| `WELCOME` | Initial greeting |
| `SUCCESS` | Operation successful |
| `ERROR` | Something went wrong |
| `INFO` | Information/help |
| `CHAT` | Chat message from another user |
| `GAME_START` | Game is starting |
| `BOARD_DISPLAY` | Visual board |
| `YOUR_TURN` | Your turn to move |
| `OPPONENT_TURN` | Wait for opponent |
| `GAME_END` | Game finished |
| `SCORES` | Leaderboard data |

---

## File Locations

```
Project Root: /home/muhammad-fasih/Downloads/Game_Project/TicTacToeGame/

Source Code:
  - Program.cs
  - Server.cs
  - Client.cs
  - DatabaseManager.cs
  - GameLogic.cs

Documentation:
  - README.md
  - QUICKSTART.md
  - ARCHITECTURE.md
  - PROJECT_SUMMARY.md
  - CHEATSHEET.md (this file)

Scripts:
  - run.sh

Database:
  - TicTacToeGame.db (auto-created)

Build Output:
  - bin/Debug/net8.0/
  - obj/
```

---

## Common Error Messages & Solutions

| Error | Solution |
|-------|----------|
| "Address already in use" | Use different port or kill existing process |
| "Connection refused" | Start server first |
| "Invalid move" | Check coordinates and turn |
| "Username already exists" | Use LOGIN instead of REGISTER |
| "Invalid username or password" | Check credentials |
| "You must LOGIN or REGISTER first" | Not in correct state |

---

## Performance Tips

- Keep chat messages concise
- Don't spam moves (wait for YOUR_TURN)
- Use !scores sparingly
- Disconnect cleanly with `quit`

---

## Development Commands

```bash
# Add new package
dotnet add package PackageName

# List packages
dotnet list package

# Update packages
dotnet restore

# Run with specific framework
dotnet run --framework net8.0

# Publish for deployment
dotnet publish -c Release

# Create self-contained executable
dotnet publish -c Release -r linux-x64 --self-contained
```

---

## Quick Reference Card

**To Play:**
1. Start server: `dotnet run server`
2. Connect client: `dotnet run client`
3. Register: `REGISTER yourname yourpass`
4. Join game: `!join`
5. Make moves: `MOVE row col`
6. View scores: `!scores`
7. Quit: `quit`

**To Win:**
- Get 3 X's or O's in a row (horizontal, vertical, or diagonal)

**To Draw:**
- Fill entire board with no winner

---

**Print this cheat sheet for quick reference!**
