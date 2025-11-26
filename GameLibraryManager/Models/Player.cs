using System;
using System.Collections.Generic;

namespace GameLibraryManager.Models
{
    public class Player
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public List<GameStat> Stats { get; set; }

        public Player(int id, string username)
        {
            Id = id;
            Username = username;
            Stats = new List<GameStat>();
        }

        public void AddStat(GameStat stat)
        {
            Stats.Add(stat);
        }

        /// <summary>
        /// Updates an existing game stat or adds a new one if the game doesn't exist
        /// </summary>
        public bool UpdateStat(string gameName, double hoursPlayed, int highScore)
        {
            // Search for existing stat (case-insensitive)
            var existingStat = Stats.Find(s => s.GameName.Equals(gameName, StringComparison.OrdinalIgnoreCase));
            
            if (existingStat != null)
            {
                // Update existing stat
                existingStat.HoursPlayed = hoursPlayed;
                existingStat.HighScore = highScore;
                return true; // Indicates update
            }
            else
            {
                // Add new stat if game doesn't exist
                Stats.Add(new GameStat(gameName, hoursPlayed, highScore));
                return false; // Indicates new addition
            }
        }

        /// <summary>
        /// Calculates total hours played across all games
        /// </summary>
        public double GetTotalHoursPlayed()
        {
            double total = 0;
            foreach (var stat in Stats)
            {
                total += stat.HoursPlayed;
            }
            return total;
        }

        public override string ToString()
        {
            return $"ID: {Id}, Username: {Username}, Games Played: {Stats.Count}";
        }
    }
}
