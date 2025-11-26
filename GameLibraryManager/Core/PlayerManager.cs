using System;
using System.Collections.Generic;
using System.Linq;
using GameLibraryManager.Models;
using GameLibraryManager.Services;

namespace GameLibraryManager.Core
{
    public class PlayerManager
    {
        private List<Player> _players;
        private readonly IStorage<Player> _storage;
        private readonly ILogger _logger;
        private readonly string _filePath;

        public PlayerManager(IStorage<Player> storage, ILogger logger, string filePath)
        {
            _storage = storage;
            _logger = logger;
            _filePath = filePath;
            _players = _storage.Load(_filePath);
        }

        public void AddPlayer(Player player)
        {
            // Check if ID already exists
            if (BinarySearchById(player.Id) != null)
            {
                throw new InvalidOperationException($"Player with ID {player.Id} already exists.");
            }
            
            _players.Add(player);
            // Sort by ID to keep binary search valid
            _players.Sort((p1, p2) => p1.Id.CompareTo(p2.Id));
            
            SaveChanges();
            _logger.Log($"Player added: {player.Username} (ID: {player.Id})");
        }

        public void AddGameStat(int playerId, GameStat stat)
        {
            var player = BinarySearchById(playerId);
            if (player == null)
            {
                throw new KeyNotFoundException($"Player with ID {playerId} not found.");
            }

            player.AddStat(stat);
            SaveChanges();
            _logger.Log($"Stat added for player {player.Username}: {stat.GameName}");
        }

        /// <summary>
        /// Updates an existing game stat for a player or adds it if it doesn't exist
        /// </summary>
        public void UpdateGameStat(int playerId, string gameName, double hoursPlayed, int highScore)
        {
            var player = BinarySearchById(playerId);
            if (player == null)
            {
                throw new KeyNotFoundException($"Player with ID {playerId} not found.");
            }

            bool wasUpdated = player.UpdateStat(gameName, hoursPlayed, highScore);
            SaveChanges();
            
            if (wasUpdated)
            {
                _logger.Log($"Stat updated for player {player.Username}: {gameName} - {hoursPlayed} hrs, Score: {highScore}");
            }
            else
            {
                _logger.Log($"New stat added for player {player.Username}: {gameName} - {hoursPlayed} hrs, Score: {highScore}");
            }
        }

        public Player BinarySearchById(int id)
        {
            int left = 0;
            int right = _players.Count - 1;

            while (left <= right)
            {
                int mid = left + (right - left) / 2;
                if (_players[mid].Id == id)
                {
                    return _players[mid];
                }
                if (_players[mid].Id < id)
                {
                    left = mid + 1;
                }
                else
                {
                    right = mid - 1;
                }
            }
            return null;
        }

        public Player LinearSearchByUsername(string username)
        {
            foreach (var player in _players)
            {
                if (player.Username.Equals(username, StringComparison.OrdinalIgnoreCase))
                {
                    return player;
                }
            }
            return null;
        }

        public List<Player> GetAllPlayers()
        {
            return _players;
        }

        public void SortByScoreDesc()
        {
            // Manual Bubble Sort implementation based on total high score
             int n = _players.Count;
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    int score1 = _players[j].Stats.Sum(s => s.HighScore);
                    int score2 = _players[j + 1].Stats.Sum(s => s.HighScore);

                    if (score1 < score2)
                    {
                        // Swap
                        var temp = _players[j];
                        _players[j] = _players[j + 1];
                        _players[j + 1] = temp;
                    }
                }
            }
            _logger.Log("Players sorted by total score (descending).");
        }

        /// <summary>
        /// Sorts players by total hours played in descending order using bubble sort
        /// </summary>
        public void SortByHoursPlayedDesc()
        {
            int n = _players.Count;
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    double hours1 = _players[j].GetTotalHoursPlayed();
                    double hours2 = _players[j + 1].GetTotalHoursPlayed();

                    if (hours1 < hours2)
                    {
                        // Swap
                        var temp = _players[j];
                        _players[j] = _players[j + 1];
                        _players[j + 1] = temp;
                    }
                }
            }
            _logger.Log("Players sorted by total hours played (descending).");
        }

        /// <summary>
        /// Gets the most active players report (sorted by total hours played)
        /// </summary>
        public List<Player> GetMostActivePlayersReport(int topN = 0)
        {
            SortByHoursPlayedDesc();
            
            if (topN > 0 && topN < _players.Count)
            {
                return _players.GetRange(0, topN);
            }
            
            return _players;
        }

        private void SaveChanges()
        {
            _storage.Save(_players, _filePath);
        }
    }
}
