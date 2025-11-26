using NUnit.Framework;
using GameLibraryManager.Models;
using System.Linq;

namespace GameLibraryManager.Tests
{
    public class PlayerTests
    {
        [Test]
        public void Player_Initialization_ShouldSetPropertiesCorrectly()
        {
            // Arrange
            int id = 1;
            string username = "TestUser";

            // Act
            Player player = new Player(id, username);

            // Assert
            Assert.AreEqual(id, player.Id);
            Assert.AreEqual(username, player.Username);
            Assert.IsNotNull(player.Stats);
            Assert.IsEmpty(player.Stats);
        }

        [Test]
        public void AddStat_ShouldAddStatToPlayer()
        {
            // Arrange
            Player player = new Player(1, "TestUser");
            GameStat stat = new GameStat("Game1", 10.5, 100);

            // Act
            player.AddStat(stat);

            // Assert
            Assert.AreEqual(1, player.Stats.Count);
            Assert.AreEqual("Game1", player.Stats[0].GameName);
        }

        [Test]
        public void UpdateStat_ExistingGame_ShouldUpdateValues()
        {
            // Arrange
            Player player = new Player(1, "TestUser");
            player.AddStat(new GameStat("Game1", 10.5, 100));

            // Act
            bool wasUpdated = player.UpdateStat("Game1", 20.0, 200);

            // Assert
            Assert.IsTrue(wasUpdated);
            Assert.AreEqual(1, player.Stats.Count);
            Assert.AreEqual(20.0, player.Stats[0].HoursPlayed);
            Assert.AreEqual(200, player.Stats[0].HighScore);
        }

        [Test]
        public void UpdateStat_NewGame_ShouldAddNewStat()
        {
            // Arrange
            Player player = new Player(1, "TestUser");
            player.AddStat(new GameStat("Game1", 10.5, 100));

            // Act
            bool wasUpdated = player.UpdateStat("Game2", 15.0, 150);

            // Assert
            Assert.IsFalse(wasUpdated);
            Assert.AreEqual(2, player.Stats.Count);
            Assert.AreEqual("Game2", player.Stats[1].GameName);
        }

        [Test]
        public void UpdateStat_CaseInsensitive_ShouldUpdateExistingGame()
        {
            // Arrange
            Player player = new Player(1, "TestUser");
            player.AddStat(new GameStat("Game1", 10.5, 100));

            // Act
            bool wasUpdated = player.UpdateStat("game1", 20.0, 200);

            // Assert
            Assert.IsTrue(wasUpdated);
            Assert.AreEqual(1, player.Stats.Count);
            Assert.AreEqual(20.0, player.Stats[0].HoursPlayed);
        }

        [Test]
        public void GetTotalHoursPlayed_MultipleGames_ShouldReturnCorrectSum()
        {
            // Arrange
            Player player = new Player(1, "TestUser");
            player.AddStat(new GameStat("Game1", 10.5, 100));
            player.AddStat(new GameStat("Game2", 15.0, 150));
            player.AddStat(new GameStat("Game3", 5.5, 50));

            // Act
            double totalHours = player.GetTotalHoursPlayed();

            // Assert
            Assert.AreEqual(31.0, totalHours);
        }

        [Test]
        public void GetTotalHoursPlayed_NoGames_ShouldReturnZero()
        {
            // Arrange
            Player player = new Player(1, "TestUser");

            // Act
            double totalHours = player.GetTotalHoursPlayed();

            // Assert
            Assert.AreEqual(0, totalHours);
        }
    }
}
