using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace TicTacToeGame
{
    /// <summary>
    /// Enumeration for client connection states
    /// </summary>
    public enum ClientState
    {
        Login,      // Client must login or register
        Chatting,   // Client is in the chat lobby
        Playing     // Client is playing a game
    }

    /// <summary>
    /// Represents a connected client with their state and network stream
    /// </summary>
    public class ClientInfo
    {
        public TcpClient Client { get; set; }
        public NetworkStream Stream { get; set; }
        public StreamReader Reader { get; set; }
        public StreamWriter Writer { get; set; }
        public string? Username { get; set; }
        public ClientState State { get; set; }
        public int PlayerNumber { get; set; } // 0=not playing, 1=Player1, 2=Player2

        public ClientInfo(TcpClient client)
        {
            Client = client;
            Stream = client.GetStream();
            Reader = new StreamReader(Stream, Encoding.UTF8);
            Writer = new StreamWriter(Stream, Encoding.UTF8) { AutoFlush = true };
            State = ClientState.Login;
            PlayerNumber = 0;
        }

        public void SendMessage(string message)
        {
            try
            {
                Writer.WriteLine(message);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[SERVER] Error sending message to {Username}: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Server class that manages all client connections, game logic, and database operations
    /// </summary>
    public class Server
    {
        private TcpListener _listener;
        private readonly List<ClientInfo> _clients;
        private readonly DatabaseManager _dbManager;
        private readonly GameLogic _gameLogic;
        private readonly object _lock = new object();
        private bool _isRunning;

        // Game matchmaking
        private ClientInfo? _player1;
        private ClientInfo? _player2;

        public Server(int port = 5000)
        {
            _listener = new TcpListener(IPAddress.Any, port);
            _clients = new List<ClientInfo>();
            _dbManager = new DatabaseManager();
            _gameLogic = new GameLogic();
            _isRunning = false;
        }

        /// <summary>
        /// Starts the server and begins accepting client connections
        /// </summary>
        public void Start()
        {
            try
            {
                _listener.Start();
                _isRunning = true;
                Console.WriteLine($"[SERVER] Server started on port {((IPEndPoint)_listener.LocalEndpoint).Port}");
                Console.WriteLine("[SERVER] Waiting for connections...");

                // Accept clients in a loop
                while (_isRunning)
                {
                    TcpClient client = _listener.AcceptTcpClient();
                    Console.WriteLine($"[SERVER] New client connected from {client.Client.RemoteEndPoint}");

                    // Handle each client in a separate thread
                    Thread clientThread = new Thread(() => HandleClient(client));
                    clientThread.IsBackground = true;
                    clientThread.Start();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[SERVER ERROR] {ex.Message}");
            }
        }

        /// <summary>
        /// Handles communication with a single client
        /// </summary>
        private void HandleClient(TcpClient tcpClient)
        {
            ClientInfo clientInfo = new ClientInfo(tcpClient);
            
            try
            {
                lock (_lock)
                {
                    _clients.Add(clientInfo);
                }

                // Welcome message
                clientInfo.SendMessage("WELCOME|Welcome to Tic-Tac-Toe Chat Server!");
                clientInfo.SendMessage("PROMPT|Please LOGIN or REGISTER (Type: LOGIN username password OR REGISTER username password)");

                string? message;
                while ((message = clientInfo.Reader.ReadLine()) != null)
                {
                    Console.WriteLine($"[SERVER] Received from {clientInfo.Username ?? "Unknown"}: {message}");
                    ProcessMessage(clientInfo, message);
                }
            }
            catch (IOException)
            {
                Console.WriteLine($"[SERVER] Client {clientInfo.Username ?? "Unknown"} disconnected.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[SERVER ERROR] Error handling client: {ex.Message}");
            }
            finally
            {
                DisconnectClient(clientInfo);
            }
        }

        /// <summary>
        /// Processes messages from clients based on their current state
        /// </summary>
        private void ProcessMessage(ClientInfo client, string message)
        {
            var parts = message.Split(' ', 2);
            string command = parts[0].ToUpper();

            switch (client.State)
            {
                case ClientState.Login:
                    HandleLoginState(client, command, parts);
                    break;

                case ClientState.Chatting:
                    HandleChattingState(client, message);
                    break;

                case ClientState.Playing:
                    HandlePlayingState(client, message);
                    break;
            }
        }

        /// <summary>
        /// Handles messages when client is in Login state
        /// </summary>
        private void HandleLoginState(ClientInfo client, string command, string[] parts)
        {
            if (command == "LOGIN" || command == "REGISTER")
            {
                if (parts.Length < 2)
                {
                    client.SendMessage("ERROR|Invalid format. Use: LOGIN username password OR REGISTER username password");
                    return;
                }

                var credentials = parts[1].Split(' ', 2);
                if (credentials.Length < 2)
                {
                    client.SendMessage("ERROR|Please provide both username and password.");
                    return;
                }

                string username = credentials[0];
                string password = credentials[1];

                if (command == "LOGIN")
                {
                    if (_dbManager.ValidateLogin(username, password))
                    {
                        // Check if user is already logged in
                        lock (_lock)
                        {
                            if (_clients.Any(c => c.Username == username && c != client))
                            {
                                client.SendMessage("ERROR|User already logged in from another connection.");
                                return;
                            }
                        }

                        client.Username = username;
                        client.State = ClientState.Chatting;
                        client.SendMessage($"SUCCESS|Welcome back, {username}! You are now in the chat lobby.");
                        client.SendMessage("INFO|Commands: !join (join game queue), !scores (view leaderboard), or chat with others");
                        BroadcastToChat($"[SERVER] {username} joined the chat.", client);
                        Console.WriteLine($"[SERVER] {username} logged in successfully.");
                    }
                    else
                    {
                        client.SendMessage("ERROR|Invalid username or password.");
                    }
                }
                else // REGISTER
                {
                    if (_dbManager.RegisterUser(username, password))
                    {
                        client.Username = username;
                        client.State = ClientState.Chatting;
                        client.SendMessage($"SUCCESS|Registration successful! Welcome, {username}!");
                        client.SendMessage("INFO|Commands: !join (join game queue), !scores (view leaderboard), or chat with others");
                        BroadcastToChat($"[SERVER] {username} joined the chat.", client);
                        Console.WriteLine($"[SERVER] {username} registered and logged in.");
                    }
                    else
                    {
                        client.SendMessage("ERROR|Username already exists. Please try a different username or LOGIN.");
                    }
                }
            }
            else
            {
                client.SendMessage("ERROR|You must LOGIN or REGISTER first.");
            }
        }

        /// <summary>
        /// Handles messages when client is in Chatting state
        /// </summary>
        private void HandleChattingState(ClientInfo client, string message)
        {
            if (message.StartsWith("!"))
            {
                var parts = message.Split(' ', 2);
                string command = parts[0].ToLower();

                switch (command)
                {
                    case "!join":
                        HandleJoinGame(client);
                        break;

                    case "!scores":
                        HandleScoresCommand(client);
                        break;

                    default:
                        client.SendMessage($"ERROR|Unknown command: {command}");
                        break;
                }
            }
            else
            {
                // Regular chat message - broadcast to all chatting users
                BroadcastToChat($"[{client.Username}] {message}", client);
            }
        }

        /// <summary>
        /// Handles the !join command for matchmaking
        /// </summary>
        private void HandleJoinGame(ClientInfo client)
        {
            lock (_lock)
            {
                // Check if already in a game
                if (client.State == ClientState.Playing)
                {
                    client.SendMessage("ERROR|You are already in a game.");
                    return;
                }

                // Try to match with waiting player
                if (_player1 == null)
                {
                    _player1 = client;
                    client.PlayerNumber = 1;
                    client.State = ClientState.Playing;
                    client.SendMessage("INFO|Waiting for opponent...");
                    Console.WriteLine($"[SERVER] {client.Username} joined queue as Player 1.");
                }
                else if (_player2 == null && _player1 != client)
                {
                    _player2 = client;
                    client.PlayerNumber = 2;
                    client.State = ClientState.Playing;
                    
                    // Start the game - null checks for safety
                    if (_player1.Username != null && _player2.Username != null)
                    {
                        _gameLogic.StartGame(_player1.Username, _player2.Username);
                        
                        _player1.SendMessage($"GAME_START|Game started! You are Player 1 (X). Opponent: {_player2.Username}");
                        _player2.SendMessage($"GAME_START|Game started! You are Player 2 (O). Opponent: {_player1.Username}");
                        
                        SendBoardUpdate();
                        SendTurnNotification();
                        
                        Console.WriteLine($"[SERVER] Game started: {_player1.Username} vs {_player2.Username}");
                    }
                }
                else
                {
                    client.SendMessage("ERROR|Game is full. Please wait.");
                }
            }
        }

        /// <summary>
        /// Handles the !scores command
        /// </summary>
        private void HandleScoresCommand(ClientInfo client)
        {
            var leaderboard = _dbManager.GetLeaderboard();
            client.SendMessage("SCORES|===== LEADERBOARD =====");
            
            if (leaderboard.Count == 0)
            {
                client.SendMessage("SCORES|No players yet.");
            }
            else
            {
                foreach (var entry in leaderboard)
                {
                    client.SendMessage($"SCORES|{entry}");
                }
            }
            
            client.SendMessage("SCORES|========================");
        }

        /// <summary>
        /// Handles messages when client is in Playing state
        /// </summary>
        private void HandlePlayingState(ClientInfo client, string message)
        {
            if (message.StartsWith("MOVE "))
            {
                try
                {
                    var parts = message.Split(' ');
                    if (parts.Length == 3)
                    {
                        int row = int.Parse(parts[1]);
                        int col = int.Parse(parts[2]);

                        lock (_lock)
                        {
                            if (_gameLogic.MakeMove(row, col, client.PlayerNumber))
                            {
                                // Move successful - update both players
                                SendBoardUpdate();

                                if (!_gameLogic.IsGameActive)
                                {
                                    // Game ended
                                    HandleGameEnd();
                                }
                                else
                                {
                                    // Continue game
                                    SendTurnNotification();
                                }
                            }
                            else
                            {
                                client.SendMessage("ERROR|Invalid move. Try again.");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[SERVER ERROR] Invalid move format: {ex.Message}");
                    client.SendMessage("ERROR|Invalid move format. Use: MOVE row col (e.g., MOVE 0 1)");
                }
            }
            else if (message.ToLower() == "!quit")
            {
                lock (_lock)
                {
                    HandlePlayerQuit(client);
                }
            }
            else
            {
                client.SendMessage("INFO|You are in a game. Make a move: MOVE row col (e.g., MOVE 0 1) or !quit to forfeit");
            }
        }

        /// <summary>
        /// Sends board update to both players
        /// </summary>
        private void SendBoardUpdate()
        {
            string boardData = _gameLogic.GetBoardData();
            string boardDisplay = EncodeSingleLinePayload(_gameLogic.GetBoardString());

            _player1?.SendMessage($"BOARD|{boardData}");
            _player1?.SendMessage($"BOARD_DISPLAY|{boardDisplay}");
            
            _player2?.SendMessage($"BOARD|{boardData}");
            _player2?.SendMessage($"BOARD_DISPLAY|{boardDisplay}");
        }

        /// <summary>
        /// Escapes multiline message payloads so each protocol message stays on one network line.
        /// </summary>
        private static string EncodeSingleLinePayload(string payload)
        {
            return payload.Replace("\r\n", "\n").Replace("\r", "\n").Replace("\n", "\\n");
        }

        /// <summary>
        /// Notifies the current player that it's their turn
        /// </summary>
        private void SendTurnNotification()
        {
            int currentPlayer = _gameLogic.GetCurrentPlayer();
            string? currentUsername = _gameLogic.GetCurrentPlayerUsername();

            if (currentPlayer == 1 && _player1 != null)
            {
                _player1.SendMessage($"YOUR_TURN|It's your turn! Make a move: MOVE row col (e.g., MOVE 0 1)");
                _player2?.SendMessage($"OPPONENT_TURN|Waiting for {currentUsername}'s move...");
            }
            else if (currentPlayer == 2 && _player2 != null)
            {
                _player2.SendMessage($"YOUR_TURN|It's your turn! Make a move: MOVE row col (e.g., MOVE 0 1)");
                _player1?.SendMessage($"OPPONENT_TURN|Waiting for {currentUsername}'s move...");
            }
        }

        /// <summary>
        /// Handles game end, updates database, and resets players to chat
        /// </summary>
        private void HandleGameEnd()
        {
            if (_gameLogic.Winner != null && _player1?.Username != null && _player2?.Username != null)
            {
                // Someone won
                string winner = _gameLogic.Winner;
                string loser = winner == _player1.Username ? _player2.Username : _player1.Username;

                _dbManager.UpdateScore(winner, "win");
                _dbManager.UpdateScore(loser, "loss");

                _player1?.SendMessage($"GAME_END|Game Over! Winner: {winner}");
                _player2?.SendMessage($"GAME_END|Game Over! Winner: {winner}");
                
                Console.WriteLine($"[SERVER] Game ended. Winner: {winner}");
            }
            else if (_gameLogic.IsDraw && _player1?.Username != null && _player2?.Username != null)
            {
                // Draw
                _dbManager.UpdateScore(_player1.Username, "draw");
                _dbManager.UpdateScore(_player2.Username, "draw");

                _player1?.SendMessage("GAME_END|Game Over! It's a draw!");
                _player2?.SendMessage("GAME_END|Game Over! It's a draw!");
                
                Console.WriteLine("[SERVER] Game ended in a draw.");
            }

            // Reset players to chatting state
            ResetGame();
        }

        /// <summary>
        /// Handles when a player quits during a game
        /// </summary>
        private void HandlePlayerQuit(ClientInfo quitter)
        {
            ClientInfo? opponent = quitter == _player1 ? _player2 : _player1;

            if (opponent?.Username != null && quitter.Username != null)
            {
                // Opponent wins by forfeit
                _dbManager.UpdateScore(opponent.Username, "win");
                _dbManager.UpdateScore(quitter.Username, "loss");

                opponent.SendMessage($"GAME_END|{quitter.Username} forfeited. You win!");
            }

            quitter.SendMessage("GAME_END|You forfeited the game.");
            
            Console.WriteLine($"[SERVER] {quitter.Username ?? "Unknown"} forfeited the game.");
            
            ResetGame();
        }

        /// <summary>
        /// Resets the game state and returns players to chat
        /// </summary>
        private void ResetGame()
        {
            if (_player1 != null)
            {
                _player1.State = ClientState.Chatting;
                _player1.PlayerNumber = 0;
                _player1.SendMessage("INFO|Returned to chat lobby. Type !join to play again or chat with others.");
            }

            if (_player2 != null)
            {
                _player2.State = ClientState.Chatting;
                _player2.PlayerNumber = 0;
                _player2.SendMessage("INFO|Returned to chat lobby. Type !join to play again or chat with others.");
            }

            _player1 = null;
            _player2 = null;
            _gameLogic.EndGame();
        }

        /// <summary>
        /// Broadcasts a message to all clients in Chatting state
        /// </summary>
        private void BroadcastToChat(string message, ClientInfo? sender = null)
        {
            lock (_lock)
            {
                foreach (var client in _clients)
                {
                    if (client.State == ClientState.Chatting && client != sender)
                    {
                        client.SendMessage($"CHAT|{message}");
                    }
                }
            }
            
            // Also send to sender if they're in chatting state
            if (sender?.State == ClientState.Chatting)
            {
                sender.SendMessage($"CHAT|{message}");
            }
        }

        /// <summary>
        /// Handles client disconnection and cleanup
        /// </summary>
        private void DisconnectClient(ClientInfo client)
        {
            lock (_lock)
            {
                // If player was in a game, handle forfeit
                if (client.State == ClientState.Playing)
                {
                    HandlePlayerQuit(client);
                }

                // Remove from clients list
                _clients.Remove(client);

                // Notify others
                if (!string.IsNullOrEmpty(client.Username))
                {
                    BroadcastToChat($"[SERVER] {client.Username} disconnected.");
                    Console.WriteLine($"[SERVER] {client.Username} disconnected.");
                }

                // Clean up resources
                try
                {
                    client.Reader?.Close();
                    client.Writer?.Close();
                    client.Stream?.Close();
                    client.Client?.Close();
                }
                catch { }
            }
        }

        /// <summary>
        /// Stops the server
        /// </summary>
        public void Stop()
        {
            _isRunning = false;
            _listener?.Stop();
            Console.WriteLine("[SERVER] Server stopped.");
        }
    }
}
