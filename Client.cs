using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace TicTacToeGame
{
    /// <summary>
    /// Client class that handles connection to the server and user interaction
    /// </summary>
    public class Client
    {
        private TcpClient? _client;
        private NetworkStream? _stream;
        private StreamReader? _reader;
        private StreamWriter? _writer;
        private bool _isConnected;
        private Thread? _receiveThread;

        public Client()
        {
            _isConnected = false;
        }

        /// <summary>
        /// Connects to the server at the specified host and port
        /// </summary>
        public bool Connect(string host = "127.0.0.1", int port = 5000)
        {
            try
            {
                _client = new TcpClient();
                _client.Connect(host, port);
                
                _stream = _client.GetStream();
                _reader = new StreamReader(_stream, Encoding.UTF8);
                _writer = new StreamWriter(_stream, Encoding.UTF8) { AutoFlush = true };
                
                _isConnected = true;
                
                Console.WriteLine($"[CLIENT] Connected to server at {host}:{port}");
                
                // Start receiving messages in a separate thread
                _receiveThread = new Thread(ReceiveMessages);
                _receiveThread.IsBackground = true;
                _receiveThread.Start();
                
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CLIENT ERROR] Failed to connect: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Continuously receives and processes messages from the server
        /// </summary>
        private void ReceiveMessages()
        {
            try
            {
                string? message;
                while (_isConnected && _reader != null && (message = _reader.ReadLine()) != null)
                {
                    ProcessServerMessage(message);
                }
            }
            catch (IOException)
            {
                if (_isConnected)
                {
                    Console.WriteLine("\n[CLIENT] Disconnected from server.");
                    _isConnected = false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[CLIENT ERROR] Error receiving message: {ex.Message}");
                _isConnected = false;
            }
        }

        /// <summary>
        /// Processes messages received from the server based on their type
        /// </summary>
        private void ProcessServerMessage(string message)
        {
            try
            {
                // Messages are in format: TYPE|Content
                var parts = message.Split(new[] { '|' }, 2);
                
                if (parts.Length < 2)
                {
                    Console.WriteLine(message);
                    return;
                }

                string type = parts[0];
                string content = parts[1];

                switch (type)
                {
                    case "WELCOME":
                        Console.WriteLine($"\n{'=',50}");
                        Console.WriteLine(content);
                        Console.WriteLine($"{'=',50}\n");
                        break;

                    case "PROMPT":
                        Console.WriteLine($"\n{content}");
                        Console.Write("> ");
                        break;

                    case "SUCCESS":
                        Console.WriteLine($"\n✓ {content}");
                        Console.Write("> ");
                        break;

                    case "ERROR":
                        Console.WriteLine($"\n✗ ERROR: {content}");
                        Console.Write("> ");
                        break;

                    case "INFO":
                        Console.WriteLine($"\nℹ {content}");
                        Console.Write("> ");
                        break;

                    case "CHAT":
                        Console.WriteLine($"\n{content}");
                        Console.Write("> ");
                        break;

                    case "GAME_START":
                        Console.WriteLine($"\n{'=',50}");
                        Console.WriteLine($"🎮 {content}");
                        Console.WriteLine($"{'=',50}");
                        break;

                    case "BOARD_DISPLAY":
                        Console.WriteLine(DecodeSingleLinePayload(content));
                        break;

                    case "BOARD":
                        // Board data is for internal use, don't display
                        break;

                    case "YOUR_TURN":
                        Console.WriteLine($"\n>> {content}");
                        Console.Write("> ");
                        break;

                    case "OPPONENT_TURN":
                        Console.WriteLine($"\n{content}");
                        break;

                    case "GAME_END":
                        Console.WriteLine($"\n{'=',50}");
                        Console.WriteLine($"🏁 {content}");
                        Console.WriteLine($"{'=',50}");
                        Console.Write("> ");
                        break;

                    case "SCORES":
                        Console.WriteLine(content);
                        break;

                    default:
                        Console.WriteLine($"\n{message}");
                        Console.Write("> ");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[CLIENT ERROR] Error processing message: {ex.Message}");
                Console.WriteLine($"Message was: {message}");
            }
        }

        /// <summary>
        /// Restores escaped multiline payloads sent over the line-oriented protocol.
        /// </summary>
        private static string DecodeSingleLinePayload(string payload)
        {
            return payload.Replace("\\n", Environment.NewLine);
        }

        /// <summary>
        /// Sends a message to the server
        /// </summary>
        public void SendMessage(string message)
        {
            try
            {
                if (_isConnected && _writer != null)
                {
                    _writer.WriteLine(message);
                }
                else
                {
                    Console.WriteLine("[CLIENT] Not connected to server.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CLIENT ERROR] Failed to send message: {ex.Message}");
                _isConnected = false;
            }
        }

        /// <summary>
        /// Main loop for handling user input
        /// </summary>
        public void Run()
        {
            if (!_isConnected)
            {
                Console.WriteLine("[CLIENT] Not connected to server.");
                return;
            }

            Console.WriteLine("\n[CLIENT] Type your messages and press Enter to send.");
            Console.WriteLine("[CLIENT] Type 'quit' to disconnect.\n");

            try
            {
                while (_isConnected)
                {
                    Console.Write("> ");
                    string? input = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(input))
                        continue;

                    if (input.ToLower() == "quit")
                    {
                        Console.WriteLine("[CLIENT] Disconnecting...");
                        break;
                    }

                    SendMessage(input);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CLIENT ERROR] {ex.Message}");
            }
            finally
            {
                Disconnect();
            }
        }

        /// <summary>
        /// Disconnects from the server and cleans up resources
        /// </summary>
        public void Disconnect()
        {
            _isConnected = false;

            try
            {
                _reader?.Close();
                _writer?.Close();
                _stream?.Close();
                _client?.Close();
            }
            catch { }

            Console.WriteLine("[CLIENT] Disconnected.");
        }
    }
}
