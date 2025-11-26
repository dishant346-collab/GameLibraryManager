using System;
using System.Collections.Generic;
using System.IO;
using GameLibraryManager.Core;
using GameLibraryManager.Models;
using GameLibraryManager.Services;

namespace GameLibraryManager
{
    class Program
    {
        static void Main(string[] args)
        {
            string dataFilePath = "players.json";
            string logFilePath = "log.txt";

            IStorage<Player> storage = new JsonStorage<Player>();
            ILogger logger = new FileLogger(logFilePath);
            PlayerManager manager = new PlayerManager(storage, logger, dataFilePath);

            bool exit = false;
            while (!exit)
            {
                try { Console.Clear(); } catch { }
                Console.WriteLine("=== Game Library & Player Stats Manager ===");
                Console.WriteLine("1. Add Player");
                Console.WriteLine("2. Add Game Stat to Player");
                Console.WriteLine("3. Update Game Stat for Player");
                Console.WriteLine("4. Search Player by ID");
                Console.WriteLine("5. Search Player by Username");
                Console.WriteLine("6. View All Players");
                Console.WriteLine("7. View Top Scores Report");
                Console.WriteLine("8. View Most Active Players Report");
                Console.WriteLine("9. Exit");
                Console.Write("Select an option: ");

                string input = Console.ReadLine();
                try
                {
                    switch (input)
                    {
                        case "1":
                            AddPlayer(manager);
                            break;
                        case "2":
                            AddGameStat(manager);
                            break;
                        case "3":
                            UpdateGameStat(manager);
                            break;
                        case "4":
                            SearchPlayerById(manager);
                            break;
                        case "5":
                            SearchPlayerByUsername(manager);
                            break;
                        case "6":
                            ViewAllPlayers(manager);
                            break;
                        case "7":
                            ViewTopScores(manager);
                            break;
                        case "8":
                            ViewMostActivePlayers(manager);
                            break;
                        case "9":
                            exit = true;
                            break;
                        default:
                            Console.WriteLine("Invalid option. Press any key to try again.");
                            Console.ReadKey();
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"An error occurred: {ex.Message}");
                    Console.WriteLine("Press any key to continue...");
                    Console.ReadKey();
                }
            }
        }

        static void AddPlayer(PlayerManager manager)
        {
            Console.Write("Enter Player ID: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid ID format.");
                Console.ReadKey();
                return;
            }

            Console.Write("Enter Username: ");
            string username = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(username))
            {
                Console.WriteLine("Username cannot be empty.");
                Console.ReadKey();
                return;
            }

            manager.AddPlayer(new Player(id, username));
            Console.WriteLine("Player added successfully. Press any key to continue.");
            Console.ReadKey();
        }

        static void AddGameStat(PlayerManager manager)
        {
            Console.Write("Enter Player ID: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid ID format.");
                Console.ReadKey();
                return;
            }

            Console.Write("Enter Game Name: ");
            string gameName = Console.ReadLine();

            Console.Write("Enter Hours Played: ");
            if (!double.TryParse(Console.ReadLine(), out double hours))
            {
                Console.WriteLine("Invalid hours format.");
                Console.ReadKey();
                return;
            }

            Console.Write("Enter High Score: ");
            if (!int.TryParse(Console.ReadLine(), out int score))
            {
                Console.WriteLine("Invalid score format.");
                Console.ReadKey();
                return;
            }

            manager.AddGameStat(id, new GameStat(gameName, hours, score));
            Console.WriteLine("Stat added successfully. Press any key to continue.");
            Console.ReadKey();
        }

        static void SearchPlayerById(PlayerManager manager)
        {
            Console.Write("Enter Player ID: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid ID format.");
                Console.ReadKey();
                return;
            }

            var player = manager.BinarySearchById(id);
            if (player != null)
            {
                Console.WriteLine("Player Found:");
                Console.WriteLine(player);
                foreach (var stat in player.Stats)
                {
                    Console.WriteLine($" - {stat}");
                }
            }
            else
            {
                Console.WriteLine("Player not found.");
            }
            Console.ReadKey();
        }

        static void SearchPlayerByUsername(PlayerManager manager)
        {
            Console.Write("Enter Username: ");
            string username = Console.ReadLine();

            var player = manager.LinearSearchByUsername(username);
            if (player != null)
            {
                Console.WriteLine("Player Found:");
                Console.WriteLine(player);
                foreach (var stat in player.Stats)
                {
                    Console.WriteLine($" - {stat}");
                }
            }
            else
            {
                Console.WriteLine("Player not found.");
            }
            Console.ReadKey();
        }

        static void ViewAllPlayers(PlayerManager manager)
        {
            var players = manager.GetAllPlayers();
            if (players.Count == 0)
            {
                Console.WriteLine("No players found.");
            }
            else
            {
                foreach (var player in players)
                {
                    Console.WriteLine(player);
                }
            }
            Console.ReadKey();
        }

        static void UpdateGameStat(PlayerManager manager)
        {
            Console.Write("Enter Player ID: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid ID format.");
                Console.ReadKey();
                return;
            }

            Console.Write("Enter Game Name: ");
            string gameName = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(gameName))
            {
                Console.WriteLine("Game name cannot be empty.");
                Console.ReadKey();
                return;
            }

            Console.Write("Enter New Hours Played: ");
            if (!double.TryParse(Console.ReadLine(), out double hours))
            {
                Console.WriteLine("Invalid hours format.");
                Console.ReadKey();
                return;
            }

            Console.Write("Enter New High Score: ");
            if (!int.TryParse(Console.ReadLine(), out int score))
            {
                Console.WriteLine("Invalid score format.");
                Console.ReadKey();
                return;
            }

            manager.UpdateGameStat(id, gameName, hours, score);
            Console.WriteLine("Stat updated successfully. Press any key to continue.");
            Console.ReadKey();
        }

        static void ViewTopScores(PlayerManager manager)
        {
            manager.SortByScoreDesc();
            var players = manager.GetAllPlayers();
            Console.WriteLine("Top Players by Total High Score:");
            foreach (var player in players)
            {
                int totalScore = 0;
                foreach (var stat in player.Stats)
                {
                    totalScore += stat.HighScore;
                }
                Console.WriteLine($"{player.Username}: {totalScore} points");
            }
            Console.ReadKey();
        }

        static void ViewMostActivePlayers(PlayerManager manager)
        {
            Console.Write("Enter number of top players to display (0 for all): ");
            if (!int.TryParse(Console.ReadLine(), out int topN))
            {
                topN = 0;
            }

            var players = manager.GetMostActivePlayersReport(topN);
            
            if (players.Count == 0)
            {
                Console.WriteLine("No players found.");
            }
            else
            {
                Console.WriteLine("\nMost Active Players by Total Hours Played:");
                Console.WriteLine("============================================");
                
                for (int i = 0; i < players.Count; i++)
                {
                    double totalHours = players[i].GetTotalHoursPlayed();
                    Console.WriteLine($"{i + 1}. {players[i].Username}: {totalHours:F2} hours");
                }
            }
            
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
    }
}
