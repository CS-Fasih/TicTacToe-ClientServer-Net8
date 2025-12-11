using System;

namespace TicTacToeGame
{
    /// <summary>
    /// Main entry point for the Tic-Tac-Toe Client-Server application
    /// Allows switching between Server and Client mode using command-line arguments
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(@"
╔════════════════════════════════════════════════════════════╗
║         TIC-TAC-TOE CHAT & GAME SERVER/CLIENT             ║
║                     Version 1.0                            ║
╚════════════════════════════════════════════════════════════╝
");

            // Determine mode from command-line arguments
            if (args.Length > 0)
            {
                string mode = args[0].ToLower();

                switch (mode)
                {
                    case "server":
                    case "-server":
                    case "--server":
                        RunServer(args);
                        break;

                    case "client":
                    case "-client":
                    case "--client":
                        RunClient(args);
                        break;

                    default:
                        ShowUsage();
                        break;
                }
            }
            else
            {
                // Interactive mode selection
                ShowUsage();
                Console.Write("\nSelect mode (1 for Server, 2 for Client): ");
                string? choice = Console.ReadLine();

                if (choice == "1")
                {
                    RunServer(Array.Empty<string>());
                }
                else if (choice == "2")
                {
                    RunClient(Array.Empty<string>());
                }
                else
                {
                    Console.WriteLine("Invalid choice. Exiting.");
                }
            }
        }

        /// <summary>
        /// Displays usage instructions
        /// </summary>
        static void ShowUsage()
        {
            Console.WriteLine(@"
USAGE:
  dotnet run server [port]           - Start server (default port: 5000)
  dotnet run client [host] [port]    - Start client (default: 127.0.0.1:5000)

EXAMPLES:
  dotnet run server                  - Start server on port 5000
  dotnet run server 8080             - Start server on port 8080
  dotnet run client                  - Connect to 127.0.0.1:5000
  dotnet run client 192.168.1.10     - Connect to 192.168.1.10:5000
  dotnet run client 192.168.1.10 8080 - Connect to 192.168.1.10:8080

FEATURES:
  ✓ User Registration & Login
  ✓ Real-time Chat Lobby
  ✓ Tic-Tac-Toe Game Matchmaking
  ✓ SQLite Database for User Stats
  ✓ Leaderboard (!scores command)
  ✓ State Management (Login -> Chat -> Playing)

COMMANDS (in chat):
  !join   - Join the game queue
  !scores - View leaderboard
  quit    - Disconnect from server
");
        }

        /// <summary>
        /// Runs the server mode
        /// </summary>
        static void RunServer(string[] args)
        {
            int port = 5000;

            // Parse port from arguments if provided
            if (args.Length > 1 && int.TryParse(args[1], out int customPort))
            {
                port = customPort;
            }

            Console.WriteLine($"\n[MODE] Starting in SERVER mode on port {port}...\n");

            try
            {
                var server = new Server(port);
                
                // Handle Ctrl+C gracefully
                Console.CancelKeyPress += (sender, e) =>
                {
                    e.Cancel = true;
                    Console.WriteLine("\n[SERVER] Shutting down...");
                    server.Stop();
                    Environment.Exit(0);
                };

                server.Start();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[ERROR] Failed to start server: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
            }
        }

        /// <summary>
        /// Runs the client mode
        /// </summary>
        static void RunClient(string[] args)
        {
            string host = "127.0.0.1";
            int port = 5000;

            // Parse host and port from arguments if provided
            if (args.Length > 1)
            {
                host = args[1];
            }

            if (args.Length > 2 && int.TryParse(args[2], out int customPort))
            {
                port = customPort;
            }

            Console.WriteLine($"\n[MODE] Starting in CLIENT mode...");
            Console.WriteLine($"[MODE] Connecting to {host}:{port}...\n");

            try
            {
                var client = new Client();

                if (client.Connect(host, port))
                {
                    client.Run();
                }
                else
                {
                    Console.WriteLine($"\n[ERROR] Failed to connect to server at {host}:{port}");
                    Console.WriteLine("Make sure the server is running and the address is correct.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[ERROR] Client error: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
            }
        }
    }
}
