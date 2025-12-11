using System;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Collections.Generic;

namespace TicTacToeGame
{
    /// <summary>
    /// Manages all database operations for the Tic-Tac-Toe game
    /// Handles user registration, login validation, and score updates
    /// </summary>
    public class DatabaseManager
    {
        private readonly string _connectionString;
        private readonly string _dbFilePath;

        public DatabaseManager(string dbFileName = "TicTacToeGame.db")
        {
            // Use Path.Combine for cross-platform compatibility
            // AppDomain.CurrentDomain.BaseDirectory ensures the database is created
            // relative to the application binary location, not the working directory
            _dbFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, dbFileName);
            _connectionString = $"Data Source={_dbFilePath};Version=3;";
            
            InitializeDatabase();
        }

        /// <summary>
        /// Checks if database exists, creates it and the Users table if needed
        /// </summary>
        private void InitializeDatabase()
        {
            try
            {
                bool dbExists = File.Exists(_dbFilePath);
                
                if (!dbExists)
                {
                    Console.WriteLine($"[DB] Creating new database at: {_dbFilePath}");
                    SQLiteConnection.CreateFile(_dbFilePath);
                }

                // Create Users table if it doesn't exist
                using (var connection = new SQLiteConnection(_connectionString))
                {
                    connection.Open();
                    
                    string createTableQuery = @"
                        CREATE TABLE IF NOT EXISTS Users (
                            ID INTEGER PRIMARY KEY AUTOINCREMENT,
                            Username TEXT UNIQUE NOT NULL,
                            Password TEXT NOT NULL,
                            Wins INTEGER DEFAULT 0,
                            Losses INTEGER DEFAULT 0,
                            Draws INTEGER DEFAULT 0
                        )";
                    
                    using (var command = new SQLiteCommand(createTableQuery, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                    
                    Console.WriteLine("[DB] Database initialized successfully.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DB ERROR] Failed to initialize database: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Registers a new user in the database
        /// </summary>
        /// <param name="username">The username to register</param>
        /// <param name="password">The password for the user</param>
        /// <returns>True if registration successful, false if username already exists</returns>
        public bool RegisterUser(string username, string password)
        {
            try
            {
                using (var connection = new SQLiteConnection(_connectionString))
                {
                    connection.Open();
                    
                    string insertQuery = @"
                        INSERT INTO Users (Username, Password, Wins, Losses, Draws)
                        VALUES (@username, @password, 0, 0, 0)";
                    
                    using (var command = new SQLiteCommand(insertQuery, connection))
                    {
                        command.Parameters.AddWithValue("@username", username);
                        command.Parameters.AddWithValue("@password", password);
                        
                        command.ExecuteNonQuery();
                    }
                }
                
                Console.WriteLine($"[DB] User '{username}' registered successfully.");
                return true;
            }
            catch (SQLiteException ex) when (ex.Message.Contains("UNIQUE constraint failed"))
            {
                Console.WriteLine($"[DB] Username '{username}' already exists.");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DB ERROR] Registration failed: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Validates user login credentials
        /// </summary>
        /// <param name="username">The username to validate</param>
        /// <param name="password">The password to validate</param>
        /// <returns>True if credentials are valid, false otherwise</returns>
        public bool ValidateLogin(string username, string password)
        {
            try
            {
                using (var connection = new SQLiteConnection(_connectionString))
                {
                    connection.Open();
                    
                    string selectQuery = @"
                        SELECT COUNT(*) FROM Users 
                        WHERE Username = @username AND Password = @password";
                    
                    using (var command = new SQLiteCommand(selectQuery, connection))
                    {
                        command.Parameters.AddWithValue("@username", username);
                        command.Parameters.AddWithValue("@password", password);
                        
                        long count = (long)command.ExecuteScalar();
                        return count > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DB ERROR] Login validation failed: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Updates the game statistics for a user
        /// </summary>
        /// <param name="username">The username to update</param>
        /// <param name="result">The game result: "win", "loss", or "draw"</param>
        public void UpdateScore(string username, string result)
        {
            try
            {
                using (var connection = new SQLiteConnection(_connectionString))
                {
                    connection.Open();
                    
                    string updateQuery = result.ToLower() switch
                    {
                        "win" => "UPDATE Users SET Wins = Wins + 1 WHERE Username = @username",
                        "loss" => "UPDATE Users SET Losses = Losses + 1 WHERE Username = @username",
                        "draw" => "UPDATE Users SET Draws = Draws + 1 WHERE Username = @username",
                        _ => throw new ArgumentException($"Invalid result: {result}")
                    };
                    
                    using (var command = new SQLiteCommand(updateQuery, connection))
                    {
                        command.Parameters.AddWithValue("@username", username);
                        command.ExecuteNonQuery();
                    }
                }
                
                Console.WriteLine($"[DB] Updated score for '{username}': {result}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DB ERROR] Score update failed: {ex.Message}");
            }
        }

        /// <summary>
        /// Retrieves the leaderboard, sorted by wins (descending)
        /// </summary>
        /// <returns>List of user statistics as formatted strings</returns>
        public List<string> GetLeaderboard()
        {
            var leaderboard = new List<string>();
            
            try
            {
                using (var connection = new SQLiteConnection(_connectionString))
                {
                    connection.Open();
                    
                    string selectQuery = @"
                        SELECT Username, Wins, Losses, Draws 
                        FROM Users 
                        ORDER BY Wins DESC, Losses ASC";
                    
                    using (var command = new SQLiteCommand(selectQuery, connection))
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string username = reader.GetString(0);
                            int wins = reader.GetInt32(1);
                            int losses = reader.GetInt32(2);
                            int draws = reader.GetInt32(3);
                            
                            leaderboard.Add($"{username}: W:{wins} L:{losses} D:{draws}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DB ERROR] Failed to retrieve leaderboard: {ex.Message}");
                leaderboard.Add("Error retrieving leaderboard.");
            }
            
            return leaderboard;
        }

        /// <summary>
        /// Checks if a username exists in the database
        /// </summary>
        /// <param name="username">The username to check</param>
        /// <returns>True if username exists, false otherwise</returns>
        public bool UserExists(string username)
        {
            try
            {
                using (var connection = new SQLiteConnection(_connectionString))
                {
                    connection.Open();
                    
                    string selectQuery = "SELECT COUNT(*) FROM Users WHERE Username = @username";
                    
                    using (var command = new SQLiteCommand(selectQuery, connection))
                    {
                        command.Parameters.AddWithValue("@username", username);
                        long count = (long)command.ExecuteScalar();
                        return count > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DB ERROR] Failed to check user existence: {ex.Message}");
                return false;
            }
        }
    }
}
