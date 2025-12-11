# Code Architecture & Implementation Details

## Table of Contents
1. [Project Overview](#project-overview)
2. [Class Descriptions](#class-descriptions)
3. [State Management](#state-management)
4. [Network Protocol](#network-protocol)
5. [Database Design](#database-design)
6. [Game Flow](#game-flow)

---

## Project Overview

This project implements a **multi-threaded client-server architecture** for a Tic-Tac-Toe game with integrated chat functionality. The design follows **strict OOP principles** with clear separation of concerns.

### Key Design Patterns
- **Client-Server Architecture**: Centralized game logic on server
- **State Machine Pattern**: Client state management (Login → Chat → Playing)
- **Observer Pattern**: Broadcast notifications to multiple clients
- **Repository Pattern**: DatabaseManager abstracts data access

---

## Class Descriptions

### 1. Program.cs
**Purpose**: Application entry point with mode switching

**Key Methods**:
- `Main(string[] args)`: Parses command-line arguments to determine mode
- `RunServer(string[] args)`: Initializes and starts server instance
- `RunClient(string[] args)`: Initializes and starts client instance
- `ShowUsage()`: Displays help information

**Design Decision**: Single executable that can run as server OR client based on arguments. This simplifies deployment on Ubuntu.

---

### 2. DatabaseManager.cs
**Purpose**: Handles all SQLite database operations

**Key Methods**:
```csharp
// Initialization
private void InitializeDatabase()
- Creates database file if not exists
- Creates Users table with proper schema
- Uses Path.Combine for cross-platform compatibility

// User Management
public bool RegisterUser(string username, string password)
- Inserts new user with default stats (0,0,0)
- Returns false if username exists (UNIQUE constraint)

public bool ValidateLogin(string username, string password)
- Queries database for matching credentials
- Returns true if valid, false otherwise

// Statistics
public void UpdateScore(string username, string result)
- Updates Wins/Losses/Draws for a user
- Uses switch expression for clean code

public List<string> GetLeaderboard()
- Retrieves all users sorted by Wins DESC
- Returns formatted strings for display
```

**Database Schema**:
```sql
CREATE TABLE Users (
    ID INTEGER PRIMARY KEY AUTOINCREMENT,
    Username TEXT UNIQUE NOT NULL,
    Password TEXT NOT NULL,
    Wins INTEGER DEFAULT 0,
    Losses INTEGER DEFAULT 0,
    Draws INTEGER DEFAULT 0
)
```

**Exception Handling**:
- Catches `SQLiteException` for constraint violations
- Generic `Exception` catch for unexpected errors
- All errors logged to console with context

---

### 3. GameLogic.cs
**Purpose**: Implements Tic-Tac-Toe game rules and board management

**Board Representation**:
```csharp
private int[,] _board;  // 3x3 array
// Values: 0=empty, 1=Player1(X), 2=Player2(O)
```

**Key Methods**:
```csharp
public void StartGame(string player1, string player2)
- Initializes new game
- Resets board to empty state
- Sets current player to 1

public bool MakeMove(int row, int col, int playerNumber)
- Validates: game active, correct turn, valid coordinates, empty cell
- Updates board
- Checks for win/draw
- Switches turns if game continues

private bool CheckWin(int player)
- Checks all 3 rows
- Checks all 3 columns
- Checks both diagonals
- Returns true if player has 3 in a row

private bool CheckDraw()
- Returns true if board is full (no empty cells)
- Only called when no winner exists

public string GetBoardString()
- Returns formatted visual representation
- Shows row/column labels
- Uses X for player 1, O for player 2

public string GetBoardData()
- Compact format for network transmission
- Format: "row,col,value;row,col,value;..."
```

**Win Detection Algorithm**:
```csharp
// Rows: Check if all 3 cells in a row match player
for i in 0..2:
    if board[i,0] == player AND board[i,1] == player AND board[i,2] == player:
        return WIN

// Columns: Check if all 3 cells in a column match player
for j in 0..2:
    if board[0,j] == player AND board[1,j] == player AND board[2,j] == player:
        return WIN

// Diagonals: Check both diagonal lines
if board[0,0] == player AND board[1,1] == player AND board[2,2] == player:
    return WIN
if board[0,2] == player AND board[1,1] == player AND board[2,0] == player:
    return WIN
```

---

### 4. Server.cs
**Purpose**: Manages client connections, enforces state machine, coordinates game

**Client State Enumeration**:
```csharp
public enum ClientState {
    Login,      // Must authenticate
    Chatting,   // Can chat or join game
    Playing     // In active game
}
```

**ClientInfo Class**:
```csharp
public class ClientInfo {
    TcpClient Client         // Network connection
    NetworkStream Stream     // Raw byte stream
    StreamReader Reader      // Text reading
    StreamWriter Writer      // Text writing (AutoFlush=true)
    string Username          // Authenticated username
    ClientState State        // Current state
    int PlayerNumber         // 0=not playing, 1/2=in game
}
```

**Server Fields**:
```csharp
private TcpListener _listener           // Listens for connections
private List<ClientInfo> _clients       // All connected clients
private DatabaseManager _dbManager      // Database operations
private GameLogic _gameLogic           // Current game instance
private object _lock                   // Thread synchronization
private ClientInfo _player1, _player2  // Current game players
```

**Key Methods**:

```csharp
public void Start()
- Starts TcpListener on specified port
- Infinite loop accepting connections
- Spawns new thread for each client

private void HandleClient(TcpClient tcpClient)
- Creates ClientInfo wrapper
- Sends welcome message
- Reads messages in loop
- Calls ProcessMessage for each message
- Cleans up on disconnect

private void ProcessMessage(ClientInfo client, string message)
- Routes to appropriate handler based on client.State
- Login State → HandleLoginState
- Chatting State → HandleChattingState  
- Playing State → HandlePlayingState

private void HandleLoginState(...)
- Accepts LOGIN or REGISTER commands
- Validates credentials via DatabaseManager
- Transitions to Chatting state on success

private void HandleChattingState(...)
- Routes commands (!join, !scores)
- Broadcasts regular messages as chat

private void HandleJoinGame(ClientInfo client)
- Assigns as Player 1 if slot empty
- Assigns as Player 2 if Player 1 waiting
- Starts game when both players ready
- Transitions both to Playing state

private void HandlePlayingState(...)
- Accepts "MOVE row col" commands
- Validates and executes move via GameLogic
- Broadcasts board updates to both players
- Detects game end and updates database

private void HandleGameEnd()
- Determines winner or draw
- Updates database scores
- Sends notifications to players
- Calls ResetGame()

private void ResetGame()
- Transitions players back to Chatting state
- Clears _player1 and _player2
- Ends current GameLogic instance

private void BroadcastToChat(string message, ClientInfo sender)
- Sends message to all clients in Chatting state
- Skips sender to avoid echo (optional)

private void SendBoardUpdate()
- Sends board state to both players
- Uses GetBoardData() for compact format
- Uses GetBoardString() for visual display

private void DisconnectClient(ClientInfo client)
- Handles forfeit if in game
- Removes from client list
- Notifies other users
- Closes all streams
```

**Thread Safety**:
```csharp
lock (_lock) {
    // Any operation on _clients, _player1, _player2
    // Prevents race conditions
}
```

---

### 5. Client.cs
**Purpose**: Connects to server, handles user input, displays messages

**Key Methods**:

```csharp
public bool Connect(string host, int port)
- Creates TcpClient
- Connects to server
- Initializes streams (Reader/Writer)
- Starts receive thread
- Returns true on success

private void ReceiveMessages()
- Runs in separate thread
- Infinite loop reading from server
- Calls ProcessServerMessage for each line
- Handles IOException on disconnect

private void ProcessServerMessage(string message)
- Parses "TYPE|Content" format
- Routes to appropriate display handler
- Types: WELCOME, SUCCESS, ERROR, INFO, CHAT, 
         GAME_START, BOARD_DISPLAY, YOUR_TURN, etc.

public void Run()
- Main UI loop
- Reads user input from Console
- Sends to server via SendMessage
- Exits on "quit" command

public void SendMessage(string message)
- Writes to network stream via Writer
- AutoFlush ensures immediate send

public void Disconnect()
- Closes all streams
- Closes TcpClient
- Sets _isConnected = false
```

**Message Display Formatting**:
```csharp
WELCOME     → Box with ====
SUCCESS     → ✓ prefix
ERROR       → ✗ prefix  
INFO        → ℹ prefix
GAME_START  → 🎮 with box
GAME_END    → 🏁 with box
CHAT        → Plain text
BOARD_DISPLAY → Multi-line board
```

---

## State Management

### State Transition Diagram
```
┌──────────┐
│  Login   │
│  State   │
└────┬─────┘
     │ LOGIN/REGISTER success
     ▼
┌──────────┐
│ Chatting │◄──────────┐
│  State   │           │
└────┬─────┘           │
     │ !join           │
     ▼                 │
┌──────────┐           │
│ Playing  │           │
│  State   │───────────┘
└──────────┘  Game ends
```

### State Enforcement Rules

**Login State**:
- ✅ Allowed: LOGIN, REGISTER
- ❌ Blocked: Chat, !join, !scores, MOVE

**Chatting State**:
- ✅ Allowed: Chat messages, !join, !scores, quit
- ❌ Blocked: MOVE, LOGIN, REGISTER

**Playing State**:
- ✅ Allowed: MOVE, !quit
- ❌ Blocked: Chat, !join, !scores, LOGIN, REGISTER

---

## Network Protocol

### Message Format
All messages use pipe delimiter:
```
TYPE|Content
```

### Message Types (Server → Client)

| Type | Purpose | Example |
|------|---------|---------|
| WELCOME | Initial greeting | `WELCOME\|Welcome to...` |
| PROMPT | Request input | `PROMPT\|Please LOGIN...` |
| SUCCESS | Confirm action | `SUCCESS\|Logged in!` |
| ERROR | Error notification | `ERROR\|Invalid move` |
| INFO | Information | `INFO\|Commands: !join...` |
| CHAT | Chat message | `CHAT\|[alice] Hello!` |
| GAME_START | Game begins | `GAME_START\|You are X` |
| BOARD_DISPLAY | Visual board | `BOARD_DISPLAY\|  0 1 2...` |
| BOARD | Board data | `BOARD\|0,0,1;0,1,0;...` |
| YOUR_TURN | Prompt move | `YOUR_TURN\|It's your turn` |
| OPPONENT_TURN | Wait | `OPPONENT_TURN\|Waiting...` |
| GAME_END | Game over | `GAME_END\|Winner: alice` |
| SCORES | Leaderboard | `SCORES\|alice: W:5 L:2...` |

### Message Types (Client → Server)

| Command | State | Format | Example |
|---------|-------|--------|---------|
| LOGIN | Login | `LOGIN user pass` | `LOGIN alice pass123` |
| REGISTER | Login | `REGISTER user pass` | `REGISTER bob pass456` |
| !join | Chatting | `!join` | `!join` |
| !scores | Chatting | `!scores` | `!scores` |
| MOVE | Playing | `MOVE row col` | `MOVE 1 2` |
| !quit | Playing | `!quit` | `!quit` |
| quit | Any | `quit` | `quit` |
| chat | Chatting | `any text` | `Hello everyone!` |

---

## Database Design

### ERD (Entity Relationship Diagram)
```
┌─────────────────────┐
│       Users         │
├─────────────────────┤
│ ID (PK)            │
│ Username (UNIQUE)   │
│ Password            │
│ Wins                │
│ Losses              │
│ Draws               │
└─────────────────────┘
```

### SQL Operations

**Create User**:
```sql
INSERT INTO Users (Username, Password, Wins, Losses, Draws)
VALUES ('alice', 'pass123', 0, 0, 0);
```

**Validate Login**:
```sql
SELECT COUNT(*) FROM Users 
WHERE Username = 'alice' AND Password = 'pass123';
```

**Update Win**:
```sql
UPDATE Users SET Wins = Wins + 1 
WHERE Username = 'alice';
```

**Get Leaderboard**:
```sql
SELECT Username, Wins, Losses, Draws 
FROM Users 
ORDER BY Wins DESC, Losses ASC;
```

### Data Integrity
- **PRIMARY KEY**: Ensures unique user IDs
- **UNIQUE constraint**: Prevents duplicate usernames
- **NOT NULL**: Username/Password required
- **DEFAULT values**: New users start at 0-0-0

---

## Game Flow

### Complete Game Sequence

```
1. Server starts
   └─> Initialize database
   └─> Create listener on port 5000
   └─> Wait for connections

2. Client 1 connects
   └─> Receive WELCOME message
   └─> State = Login

3. Client 1 registers
   Client: REGISTER alice pass123
   Server: INSERT into database
   Server: Send SUCCESS
   └─> State = Chatting

4. Client 2 connects
   └─> Same process
   └─> REGISTER bob pass456

5. Both in chat lobby
   alice: Hello!
   └─> Server broadcasts to bob
   bob: Hi there!
   └─> Server broadcasts to alice

6. Alice joins game
   alice: !join
   └─> Server assigns as Player 1
   └─> alice.State = Playing
   └─> alice.PlayerNumber = 1
   └─> Send "Waiting for opponent..."

7. Bob joins game
   bob: !join
   └─> Server assigns as Player 2
   └─> bob.State = Playing
   └─> bob.PlayerNumber = 2
   └─> GameLogic.StartGame("alice", "bob")
   └─> Send GAME_START to both
   └─> Send initial board
   └─> Send YOUR_TURN to alice

8. Gameplay loop
   alice: MOVE 0 0
   └─> GameLogic.MakeMove(0, 0, 1)
   └─> Validate and execute
   └─> Check win/draw (no)
   └─> Switch turn to Player 2
   └─> Broadcast updated board
   └─> Send YOUR_TURN to bob

   bob: MOVE 1 1
   └─> Same process...
   
   ... continue until win or draw ...

9. Game ends (alice wins)
   └─> GameLogic detects win
   └─> UPDATE Users SET Wins=Wins+1 WHERE Username='alice'
   └─> UPDATE Users SET Losses=Losses+1 WHERE Username='bob'
   └─> Send GAME_END to both
   └─> ResetGame()
   └─> Both return to Chatting state

10. View leaderboard
    alice: !scores
    └─> Query database
    └─> Send formatted results
    Output:
    alice: W:1 L:0 D:0
    bob: W:0 L:1 D:0
```

---

## Error Handling Strategy

### Network Errors
```csharp
try {
    // Network operation
} catch (IOException) {
    // Client disconnected - cleanup
} catch (SocketException) {
    // Network issue - log and retry
}
```

### Database Errors
```csharp
try {
    // Database operation
} catch (SQLiteException ex) {
    // Constraint violation or corruption
    // Log specific error
} catch (Exception ex) {
    // Unexpected error
    // Log full stack trace
}
```

### Game Logic Errors
```csharp
// Validation before execution
if (coordinates invalid) return false;
if (cell occupied) return false;
if (wrong turn) return false;

// Only execute if all valid
board[row, col] = player;
```

---

## Performance Considerations

### Thread Management
- One thread per client connection
- Background threads (don't block main)
- Proper cleanup on disconnect

### Database Optimization
- Connection pooling (built into SQLite)
- Prepared statements prevent SQL injection
- Indexes on Username for fast lookups

### Network Efficiency
- AutoFlush on writers for immediate send
- Compact board format for transmission
- Broadcast only to relevant clients

---

## Security Considerations

### Current Implementation
⚠️ **For Educational Use Only**

**Weaknesses**:
- Passwords stored in plaintext
- No encryption on network
- No rate limiting
- No input sanitization

### Production Recommendations
```csharp
// Password hashing
using BCrypt.Net;
string hash = BCrypt.HashPassword(password);
bool valid = BCrypt.Verify(password, hash);

// SSL/TLS
TcpClient client = new TcpClient();
SslStream sslStream = new SslStream(client.GetStream());

// Input validation
string sanitized = Regex.Replace(input, @"[^\w\s]", "");

// Rate limiting
if (requests > MAX_PER_MINUTE) {
    Thread.Sleep(COOLDOWN);
}
```

---

## Testing Strategy

### Unit Tests (Recommended)
```csharp
[Test]
public void TestWinDetection_Row() {
    var game = new GameLogic();
    game.MakeMove(0, 0, 1);
    game.MakeMove(0, 1, 1);
    game.MakeMove(0, 2, 1);
    Assert.IsFalse(game.IsGameActive);
    Assert.AreEqual("Player1", game.Winner);
}
```

### Integration Tests
1. Start server
2. Connect two clients programmatically
3. Simulate full game
4. Verify database updates
5. Check state transitions

### Manual Testing Checklist
- [ ] Server starts cleanly
- [ ] Multiple clients can connect
- [ ] Registration validates unique usernames
- [ ] Login rejects invalid credentials
- [ ] Chat broadcasts correctly
- [ ] Game matchmaking works
- [ ] Moves are validated
- [ ] Win detection accurate
- [ ] Draw detection accurate
- [ ] Database updates correctly
- [ ] Leaderboard sorts properly
- [ ] State transitions enforced
- [ ] Disconnect handling graceful
- [ ] Multiple games in sequence

---

## Extensibility

### Adding New Features

**Example: Add "Rematch" Feature**
```csharp
// In Server.cs HandleChattingState
case "!rematch":
    if (lastOpponent != null) {
        // Auto-match with previous opponent
    }
    break;
```

**Example: Add Chat During Game**
```csharp
// In Server.cs HandlePlayingState
if (!message.StartsWith("MOVE")) {
    // Broadcast to opponent only
    opponent?.SendMessage($"CHAT|[{client.Username}] {message}");
}
```

**Example: Add Game History**
```sql
CREATE TABLE GameHistory (
    GameID INTEGER PRIMARY KEY,
    Player1 TEXT,
    Player2 TEXT,
    Winner TEXT,
    Date DATETIME
);
```

---

## Conclusion

This implementation demonstrates:
- **Solid OOP principles** with clear separation of concerns
- **Robust state management** with strict enforcement
- **Proper exception handling** throughout
- **Thread-safe operations** for concurrent access
- **Cross-platform compatibility** using Path.Combine
- **Scalable architecture** ready for extensions

The code is production-quality in structure but requires security enhancements for real-world deployment.
