# Quick Start Guide - Tic-Tac-Toe Game

## 🚀 Quick Test Run (3 Terminals)

### Terminal 1 - Start Server
```bash
cd /home/muhammad-fasih/Downloads/Game_Project/TicTacToeGame
dotnet run server
```

Wait for: `[SERVER] Server started on port 5000`

---

### Terminal 2 - Player 1 (Alice)
```bash
cd /home/muhammad-fasih/Downloads/Game_Project/TicTacToeGame
dotnet run client
```

Then type:
```
REGISTER alice pass123
!join
```

Wait for Player 2 to join...

When it's your turn (you're X):
```
MOVE 0 0
MOVE 0 1
MOVE 0 2
```

---

### Terminal 3 - Player 2 (Bob)
```bash
cd /home/muhammad-fasih/Downloads/Game_Project/TicTacToeGame
dotnet run client
```

Then type:
```
REGISTER bob pass456
!join
```

Game starts! When it's your turn (you're O):
```
MOVE 1 0
MOVE 1 1
```

---

## 📊 View Results

After game ends, in either client:
```
!scores
```

Output:
```
===== LEADERBOARD =====
alice: W:1 L:0 D:0
bob: W:0 L:1 D:0
========================
```

---

## 🎮 Board Coordinates

```
  0   1   2
0   |   |   
 ---+---+---
1   |   |   
 ---+---+---
2   |   |   
```

Examples:
- Top-left: `MOVE 0 0`
- Center: `MOVE 1 1`
- Bottom-right: `MOVE 2 2`

---

## 💬 Chat Before Playing

Before typing `!join`, you can chat:
```
> Hello everyone!
> Anyone want to play?
```

---

## 🔧 Commands Summary

**Login State:**
- `LOGIN username password`
- `REGISTER username password`

**Chat Lobby:**
- `!join` - Join game queue
- `!scores` - View leaderboard
- Type anything else to chat

**In Game:**
- `MOVE row col` - Make your move
- `!quit` - Forfeit game

**Anytime:**
- `quit` - Disconnect

---

## ✅ Success Indicators

**Server Started:**
```
[SERVER] Server started on port 5000
[SERVER] Waiting for connections...
[DB] Database initialized successfully.
```

**Client Connected:**
```
[CLIENT] Connected to server at 127.0.0.1:5000
```

**Successful Login:**
```
✓ Welcome back, alice! You are now in the chat lobby.
```

**Game Started:**
```
🎮 Game started! You are Player 1 (X). Opponent: bob
```

---

## 🐛 Common Issues

**Problem:** Server won't start - "Address already in use"
**Solution:** Use different port
```bash
dotnet run server 8080
```
Then connect client:
```bash
dotnet run client 127.0.0.1 8080
```

---

**Problem:** Client can't connect
**Solution:** Make sure server is running first!

---

**Problem:** "Invalid move"
**Solution:** 
- Check coordinates (must be 0-2)
- Check if cell is empty
- Check if it's your turn

---

## 📝 Complete Game Example

**Alice (Player 1 - X):**
```
MOVE 0 0  →  X |   |   
              ---+---+---
                |   |   
              ---+---+---
                |   |   
```

**Bob (Player 2 - O):**
```
MOVE 1 1  →  X |   |   
              ---+---+---
                | O |   
              ---+---+---
                |   |   
```

**Alice:**
```
MOVE 0 1  →  X | X |   
              ---+---+---
                | O |   
              ---+---+---
                |   |   
```

**Bob:**
```
MOVE 2 2  →  X | X |   
              ---+---+---
                | O |   
              ---+---+---
                |   | O
```

**Alice:**
```
MOVE 0 2  →  X | X | X    ← Alice WINS!
              ---+---+---
                | O |   
              ---+---+---
                |   | O
```

Result:
```
🏁 Game Over! Winner: alice
```

Both players return to chat lobby automatically.

---

## 🎯 Testing Checklist

- [ ] Server starts without errors
- [ ] Client can connect
- [ ] User registration works
- [ ] User login works
- [ ] Chat messages broadcast
- [ ] Two players can join game
- [ ] Moves are validated
- [ ] Board updates for both players
- [ ] Win detection works
- [ ] Draw detection works
- [ ] Scores update in database
- [ ] Leaderboard displays correctly
- [ ] Players return to chat after game
- [ ] Can play multiple games

---

## 🏆 Challenge: Try a Draw Game

Both players try to avoid winning:

```
X | O | X
---+---+---
O | X | O
---+---+---
O | X | X
```

Then check `!scores` - both should have 1 draw!

---

## 📞 Support

If you encounter issues:
1. Check the terminal for error messages
2. Verify the server is running
3. Check the README.md for detailed troubleshooting
4. Review the code comments for implementation details
