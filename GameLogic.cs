using System;
using System.Linq;

namespace TicTacToeGame
{
    /// <summary>
    /// Handles all Tic-Tac-Toe game logic including board state, move validation, and win detection
    /// </summary>
    public class GameLogic
    {
        // The game board: 0=empty, 1=Player1 (X), 2=Player2 (O)
        private int[,] _board;
        
        // Track whose turn it is (1 or 2)
        private int _currentPlayer;
        
        // Player usernames
        public string? Player1Username { get; set; }
        public string? Player2Username { get; set; }
        
        // Game state
        public bool IsGameActive { get; private set; }
        public string? Winner { get; private set; }
        public bool IsDraw { get; private set; }

        public GameLogic()
        {
            _board = new int[3, 3];
            _currentPlayer = 1; // Player 1 starts
            IsGameActive = false;
            Winner = null;
            IsDraw = false;
        }

        /// <summary>
        /// Starts a new game with the specified players
        /// </summary>
        public void StartGame(string player1, string player2)
        {
            Player1Username = player1;
            Player2Username = player2;
            ResetBoard();
            _currentPlayer = 1;
            IsGameActive = true;
            Winner = null;
            IsDraw = false;
            
            Console.WriteLine($"[GAME] New game started: {player1} (X) vs {player2} (O)");
        }

        /// <summary>
        /// Resets the board to empty state
        /// </summary>
        private void ResetBoard()
        {
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    _board[i, j] = 0;
                }
            }
        }

        /// <summary>
        /// Returns the current player number (1 or 2)
        /// </summary>
        public int GetCurrentPlayer()
        {
            return _currentPlayer;
        }

        /// <summary>
        /// Returns the username of the current player
        /// </summary>
        public string? GetCurrentPlayerUsername()
        {
            return _currentPlayer == 1 ? Player1Username : Player2Username;
        }

        /// <summary>
        /// Validates and executes a move on the board
        /// </summary>
        /// <param name="row">Row index (0-2)</param>
        /// <param name="col">Column index (0-2)</param>
        /// <param name="playerNumber">Player making the move (1 or 2)</param>
        /// <returns>True if move is valid and executed, false otherwise</returns>
        public bool MakeMove(int row, int col, int playerNumber)
        {
            // Validate game is active
            if (!IsGameActive)
            {
                Console.WriteLine("[GAME] Game is not active.");
                return false;
            }

            // Validate it's the correct player's turn
            if (playerNumber != _currentPlayer)
            {
                Console.WriteLine($"[GAME] Not player {playerNumber}'s turn.");
                return false;
            }

            // Validate coordinates
            if (row < 0 || row > 2 || col < 0 || col > 2)
            {
                Console.WriteLine($"[GAME] Invalid coordinates: ({row}, {col})");
                return false;
            }

            // Validate cell is empty
            if (_board[row, col] != 0)
            {
                Console.WriteLine($"[GAME] Cell ({row}, {col}) is already occupied.");
                return false;
            }

            // Execute the move
            _board[row, col] = playerNumber;
            Console.WriteLine($"[GAME] Player {playerNumber} placed mark at ({row}, {col})");

            // Check for game end conditions
            if (CheckWin(playerNumber))
            {
                IsGameActive = false;
                Winner = playerNumber == 1 ? Player1Username : Player2Username;
                Console.WriteLine($"[GAME] Player {playerNumber} ({Winner}) wins!");
            }
            else if (CheckDraw())
            {
                IsGameActive = false;
                IsDraw = true;
                Console.WriteLine("[GAME] Game ended in a draw!");
            }
            else
            {
                // Switch turns
                _currentPlayer = _currentPlayer == 1 ? 2 : 1;
            }

            return true;
        }

        /// <summary>
        /// Checks if the specified player has won
        /// </summary>
        /// <param name="player">Player number to check (1 or 2)</param>
        /// <returns>True if player has won, false otherwise</returns>
        private bool CheckWin(int player)
        {
            // Check rows
            for (int i = 0; i < 3; i++)
            {
                if (_board[i, 0] == player && _board[i, 1] == player && _board[i, 2] == player)
                    return true;
            }

            // Check columns
            for (int j = 0; j < 3; j++)
            {
                if (_board[0, j] == player && _board[1, j] == player && _board[2, j] == player)
                    return true;
            }

            // Check diagonals
            if (_board[0, 0] == player && _board[1, 1] == player && _board[2, 2] == player)
                return true;

            if (_board[0, 2] == player && _board[1, 1] == player && _board[2, 0] == player)
                return true;

            return false;
        }

        /// <summary>
        /// Checks if the game is a draw (board is full with no winner)
        /// </summary>
        /// <returns>True if game is a draw, false otherwise</returns>
        private bool CheckDraw()
        {
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (_board[i, j] == 0)
                        return false; // Found an empty cell, not a draw
                }
            }
            return true; // No empty cells, it's a draw
        }

        /// <summary>
        /// Gets the current board state as a formatted string
        /// </summary>
        /// <returns>String representation of the board</returns>
        public string GetBoardString()
        {
            string boardStr = "\n";
            boardStr += "  0   1   2\n";
            
            for (int i = 0; i < 3; i++)
            {
                boardStr += i + " ";
                for (int j = 0; j < 3; j++)
                {
                    char symbol = _board[i, j] switch
                    {
                        1 => 'X',
                        2 => 'O',
                        _ => ' '
                    };
                    
                    boardStr += symbol;
                    if (j < 2) boardStr += " | ";
                }
                boardStr += "\n";
                if (i < 2) boardStr += " ---+---+---\n";
            }
            
            return boardStr;
        }

        /// <summary>
        /// Gets the board state as a compact string for network transmission
        /// Format: "row,col,player;row,col,player;..."
        /// </summary>
        public string GetBoardData()
        {
            string data = "";
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (data.Length > 0) data += ";";
                    data += $"{i},{j},{_board[i, j]}";
                }
            }
            return data;
        }

        /// <summary>
        /// Sets the board state from compact string format
        /// </summary>
        public void SetBoardData(string data)
        {
            try
            {
                var cells = data.Split(';');
                foreach (var cell in cells)
                {
                    var parts = cell.Split(',');
                    if (parts.Length == 3)
                    {
                        int row = int.Parse(parts[0]);
                        int col = int.Parse(parts[1]);
                        int value = int.Parse(parts[2]);
                        _board[row, col] = value;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GAME ERROR] Failed to set board data: {ex.Message}");
            }
        }

        /// <summary>
        /// Ends the current game
        /// </summary>
        public void EndGame()
        {
            IsGameActive = false;
            Console.WriteLine("[GAME] Game ended.");
        }
    }
}
