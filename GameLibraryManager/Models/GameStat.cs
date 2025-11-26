using System;

namespace GameLibraryManager.Models
{
    public class GameStat
    {
        public string GameName { get; set; }
        public double HoursPlayed { get; set; }
        public int HighScore { get; set; }

        public GameStat(string gameName, double hoursPlayed, int highScore)
        {
            GameName = gameName;
            HoursPlayed = hoursPlayed;
            HighScore = highScore;
        }

        public override string ToString()
        {
            return $"{GameName}: {HoursPlayed} hrs, High Score: {HighScore}";
        }
    }
}
