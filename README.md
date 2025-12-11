# Tic-Tac-Toe Chat & Game Server - README

## Project Overview

This is a **Client-Server Tic-Tac-Toe Game** with integrated chat functionality and SQLite database for persistent user data. Built using C# and .NET, this application demonstrates advanced networking concepts, state management, and database integration.

## Features

✅ **User Authentication System**
- Register new users
- Login with username/password validation
- SQLite database for persistent storage

✅ **State Management**
- Login State: Users must authenticate before accessing other features
- Chatting State: Users can chat with others and join games
- Playing State: Users actively engaged in a Tic-Tac-Toe match

✅ **Real-time Chat**
- Broadcast messages to all users in the chat lobby
- Server notifications for user joins/leaves

✅ **Tic-Tac-Toe Game**
- Automatic matchmaking with `!join` command
- Turn-based gameplay with move validation
- Win/Loss/Draw detection
- Database score tracking

✅ **Leaderboard System**
- `!scores` command to view rankings
- Sorted by wins (highest to lowest)

## Project Structure

```
TicTacToeGame/
├── Program.cs          - Main entry point with mode switching
├── Server.cs           - Server logic, client management, state handling
├── Client.cs           - Client connection and UI handling
├── DatabaseManager.cs  - SQLite database operations
├── GameLogic.cs        - Tic-Tac-Toe game rules and board management
├── TicTacToeGame.csproj - Project configuration
└── TicTacToeGame.db    - SQLite database (auto-created on first run)
```

## Technical Requirements

- **OS**: Ubuntu Linux (cross-platform compatible)
- **Framework**: .NET 8.0
- **Database**: System.Data.SQLite.Core
- **Networking**: System.Net.Sockets (TCP)

## Installation & Setup

### Prerequisites
Ensure .NET SDK is installed:
```bash
dotnet --version
```

### Build the Project
```bash
cd /home/muhammad-fasih/Downloads/Game_Project/TicTacToeGame
dotnet build
```

## Running the Application

### Method 1: Command-Line Arguments

#### Start the Server
```bash
# Default port (5000)
dotnet run server

# Custom port
dotnet run server 8080
```

#### Start a Client
```bash
# Connect to localhost:5000
dotnet run client

# Connect to specific host
dotnet run client 192.168.1.10

# Connect to specific host and port
dotnet run client 192.168.1.10 8080
```

### Method 2: Interactive Mode
Simply run without arguments and select mode:
```bash
dotnet run
```
Then choose:
- `1` for Server
- `2` for Client

## How to Play - Step by Step

### 1. Start the Server
In Terminal 1:
```bash
cd /home/muhammad-fasih/Downloads/Game_Project/TicTacToeGame
dotnet run server
```

You should see:
```
[SERVER] Server started on port 5000
[SERVER] Waiting for connections...
[DB] Database initialized successfully.
```

### 2. Connect First Client
In Terminal 2:
```bash
cd /home/muhammad-fasih/Downloads/Game_Project/TicTacToeGame
dotnet run client
```

### 3. Register or Login
First Client:
```
> REGISTER alice password123
```
or
```
> LOGIN alice password123
```

### 4. Connect Second Client
In Terminal 3:
```bash
cd /home/muhammad-fasih/Downloads/Game_Project/TicTacToeGame
dotnet run client
```

Second Client:
```
> REGISTER bob password456
```

### 5. Chat (Optional)
While in the chat lobby:
```
> Hello everyone!
```

### 6. Join Game
Both clients type:
```
> !join
```

The first player to join becomes Player 1 (X), the second becomes Player 2 (O).

### 7. Make Moves
When it's your turn:
```
> MOVE 0 0    (top-left corner)
> MOVE 1 1    (center)
> MOVE 2 2    (bottom-right corner)
```

Board coordinates:
```
  0   1   2
0   |   |   
 ---+---+---
1   |   |   
 ---+---+---
2   |   |   
```

### 8. View Leaderboard
After the game or anytime in chat:
```
> !scores
```

### 9. Disconnect
```
> quit
```

## Database Schema

The SQLite database contains a single table:

**Users Table:**
| Column   | Type    | Description                |
|----------|---------|----------------------------|
| ID       | INTEGER | Primary Key (Auto-increment)|
| Username | TEXT    | Unique username            |
| Password | TEXT    | User password              |
| Wins     | INTEGER | Number of wins             |
| Losses   | INTEGER | Number of losses           |
| Draws    | INTEGER | Number of draws            |

## Commands Reference

### Login State
- `LOGIN username password` - Authenticate existing user
- `REGISTER username password` - Create new account

### Chatting State
- `!join` - Enter game matchmaking queue
- `!scores` - Display leaderboard
- Any text - Send chat message to all users
- `quit` - Disconnect from server

### Playing State
- `MOVE row col` - Make a move (e.g., `MOVE 0 1`)
- `!quit` - Forfeit the game

## Network Protocol

Messages use a pipe-delimited format: `TYPE|Content`

**Message Types:**
- `WELCOME` - Initial server greeting
- `SUCCESS` - Successful operation confirmation
- `ERROR` - Error message
- `INFO` - Informational message
- `CHAT` - Chat message from another user
- `GAME_START` - Game has begun
- `BOARD_DISPLAY` - Visual board representation
- `YOUR_TURN` - Prompt for move
- `OPPONENT_TURN` - Waiting for opponent
- `GAME_END` - Game finished
- `SCORES` - Leaderboard data

## Code Architecture

### OOP Principles Applied

1. **Encapsulation**: Each class has well-defined responsibilities
   - `DatabaseManager` - Database operations only
   - `GameLogic` - Game rules and board state
   - `Server` - Network and client management
   - `Client` - User interface and server communication

2. **State Management**: Strict state enforcement
   - Users cannot chat without logging in
   - Users cannot make moves outside of a game
   - State transitions are controlled by the server

3. **Exception Handling**: Try-catch blocks throughout
   - Network stream failures
   - Database connection errors
   - Invalid user input

4. **Thread Safety**: Lock mechanisms for concurrent access
   - Client list modifications
   - Game state changes

## Testing the Application

### Test Scenario 1: User Registration
1. Start server
2. Connect client
3. Register new user: `REGISTER testuser pass123`
4. Verify success message
5. Check database: `TicTacToeGame.db` should contain the user

### Test Scenario 2: Full Game Flow
1. Start server
2. Connect two clients
3. Both register/login
4. Both type `!join`
5. Play a complete game
6. Check `!scores` to verify stats updated

### Test Scenario 3: Error Handling
1. Try invalid login credentials
2. Try registering duplicate username
3. Try making a move when it's not your turn
4. Try making a move in an occupied cell

## Troubleshooting

### "Address already in use" error
The port is occupied. Try a different port:
```bash
dotnet run server 8080
```

### "Connection refused" error
- Ensure the server is running
- Verify the correct IP address and port
- Check firewall settings

### Database errors
Delete `TicTacToeGame.db` to reset:
```bash
rm TicTacToeGame.db
```

### Client disconnects unexpectedly
- Check server logs for errors
- Ensure stable network connection
- Verify proper message format

## Assessment Compliance Checklist

✅ **Database Implementation**
- SQLite database with Users table
- Correct schema (ID, Username, Password, Wins, Losses, Draws)
- Register, Login, and Score Update functionality

✅ **State Management**
- Login state enforced before chatting
- Chatting state before playing
- State transitions validated by server

✅ **Game Logic & Networking**
- Matchmaking with `!join` command
- Server maintains master board
- Move validation and synchronization
- Win/Loss/Draw detection

✅ **Commands**
- `!join` - Matchmaking
- `!scores` - Leaderboard display

✅ **Code Quality**
- Strict OOP principles
- Comprehensive comments
- Exception handling throughout
- Clean, readable code with proper indentation

## Advanced Features

### Multiple Game Sessions
The current implementation supports one game at a time. To support multiple concurrent games, you would need to modify the server to maintain multiple `GameLogic` instances.

### Persistent Sessions
Currently, if a player disconnects, they're removed from the game. You could add session tokens to allow reconnection.

### Security Enhancements
For production use, consider:
- Password hashing (bcrypt, PBKDF2)
- SSL/TLS encryption
- Rate limiting
- Input sanitization

## License

This project is created for educational purposes as part of a university assessment.

## Author

Created by: Your Name
Date: November 29, 2025
Framework: .NET 8.0
Platform: Ubuntu Linux
