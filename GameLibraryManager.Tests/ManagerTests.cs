using NUnit.Framework;
using GameLibraryManager.Core;
using GameLibraryManager.Models;
using GameLibraryManager.Services;
using System.Collections.Generic;
using System.IO;

namespace GameLibraryManager.Tests
{
    // Mock Storage for testing
    public class MockStorage : IStorage<Player>
    {
        public List<Player> Data { get; set; } = new List<Player>();
        public void Save(List<Player> data, string filePath) { Data = data; }
        public List<Player> Load(string filePath) { return Data; }
    }

    // Mock Logger for testing
    public class MockLogger : ILogger
    {
        public void Log(string message) { }
    }

    public class ManagerTests
    {
        private PlayerManager _manager;
        private MockStorage _mockStorage;

        [SetUp]
        public void Setup()
        {
            _mockStorage = new MockStorage();
            _manager = new PlayerManager(_mockStorage, new MockLogger(), "test.json");
        }

        [Test]
        public void AddPlayer_ShouldAddPlayerToList()
        {
            // Arrange
            Player player = new Player(1, "User1");

            // Act
            _manager.AddPlayer(player);

            // Assert
            Assert.IsNotNull(_manager.BinarySearchById(1));
        }

        [Test]
        public void BinarySearchById_ShouldReturnCorrectPlayer()
        {
            // Arrange
            _manager.AddPlayer(new Player(1, "User1"));
            _manager.AddPlayer(new Player(2, "User2"));
            _manager.AddPlayer(new Player(3, "User3"));

            // Act
            var result = _manager.BinarySearchById(2);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual("User2", result.Username);
        }

        [Test]
        public void LinearSearchByUsername_ShouldReturnCorrectPlayer()
        {
            // Arrange
            _manager.AddPlayer(new Player(1, "User1"));
            _manager.AddPlayer(new Player(2, "User2"));

            // Act
            var result = _manager.LinearSearchByUsername("User2");

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(2, result.Id);
        }

        [Test]
        public void SortByScoreDesc_ShouldSortPlayersCorrectly()
        {
            // Arrange
            var p1 = new Player(1, "User1");
            p1.AddStat(new GameStat("G1", 1, 100));
            
            var p2 = new Player(2, "User2");
            p2.AddStat(new GameStat("G1", 1, 200));

            var p3 = new Player(3, "User3");
            p3.AddStat(new GameStat("G1", 1, 50));

            _manager.AddPlayer(p1);
            _manager.AddPlayer(p2);
            _manager.AddPlayer(p3);

            // Act
            _manager.SortByScoreDesc();
            var sorted = _manager.GetAllPlayers();

            // Assert
            Assert.AreEqual(2, sorted[0].Id); // Highest score (200)
            Assert.AreEqual(1, sorted[1].Id); // Middle score (100)
            Assert.AreEqual(3, sorted[2].Id); // Lowest score (50)
        }

        [Test]
        public void UpdateGameStat_ExistingGame_ShouldUpdateSuccessfully()
        {
            // Arrange
            var player = new Player(1, "User1");
            player.AddStat(new GameStat("Game1", 10.0, 100));
            _manager.AddPlayer(player);

            // Act
            _manager.UpdateGameStat(1, "Game1", 25.0, 250);
            var updatedPlayer = _manager.BinarySearchById(1);

            // Assert
            Assert.AreEqual(1, updatedPlayer.Stats.Count);
            Assert.AreEqual(25.0, updatedPlayer.Stats[0].HoursPlayed);
            Assert.AreEqual(250, updatedPlayer.Stats[0].HighScore);
        }

        [Test]
        public void UpdateGameStat_NewGame_ShouldAddNewStat()
        {
            // Arrange
            var player = new Player(1, "User1");
            player.AddStat(new GameStat("Game1", 10.0, 100));
            _manager.AddPlayer(player);

            // Act
            _manager.UpdateGameStat(1, "Game2", 15.0, 150);
            var updatedPlayer = _manager.BinarySearchById(1);

            // Assert
            Assert.AreEqual(2, updatedPlayer.Stats.Count);
            Assert.AreEqual("Game2", updatedPlayer.Stats[1].GameName);
        }

        [Test]
        public void UpdateGameStat_InvalidPlayerId_ShouldThrowException()
        {
            // Act & Assert
            Assert.Throws<KeyNotFoundException>(() => 
                _manager.UpdateGameStat(999, "Game1", 10.0, 100));
        }

        [Test]
        public void GetMostActivePlayersReport_ShouldReturnCorrectOrder()
        {
            // Arrange
            var p1 = new Player(1, "User1");
            p1.AddStat(new GameStat("G1", 10.0, 100));
            p1.AddStat(new GameStat("G2", 5.0, 50));

            var p2 = new Player(2, "User2");
            p2.AddStat(new GameStat("G1", 30.0, 200));

            var p3 = new Player(3, "User3");
            p3.AddStat(new GameStat("G1", 8.0, 50));

            _manager.AddPlayer(p1);
            _manager.AddPlayer(p2);
            _manager.AddPlayer(p3);

            // Act
            var report = _manager.GetMostActivePlayersReport();

            // Assert
            Assert.AreEqual(3, report.Count);
            Assert.AreEqual(2, report[0].Id); // User2: 30 hours
            Assert.AreEqual(1, report[1].Id); // User1: 15 hours
            Assert.AreEqual(3, report[2].Id); // User3: 8 hours
        }

        [Test]
        public void GetMostActivePlayersReport_WithLimit_ShouldReturnTopN()
        {
            // Arrange
            var p1 = new Player(1, "User1");
            p1.AddStat(new GameStat("G1", 10.0, 100));

            var p2 = new Player(2, "User2");
            p2.AddStat(new GameStat("G1", 30.0, 200));

            var p3 = new Player(3, "User3");
            p3.AddStat(new GameStat("G1", 8.0, 50));

            _manager.AddPlayer(p1);
            _manager.AddPlayer(p2);
            _manager.AddPlayer(p3);

            // Act
            var report = _manager.GetMostActivePlayersReport(2);

            // Assert
            Assert.AreEqual(2, report.Count);
            Assert.AreEqual(2, report[0].Id); // User2: 30 hours
            Assert.AreEqual(1, report[1].Id); // User1: 10 hours
        }

        [Test]
        public void SortByHoursPlayedDesc_ShouldSortPlayersCorrectly()
        {
            // Arrange
            var p1 = new Player(1, "User1");
            p1.AddStat(new GameStat("G1", 5.0, 100));
            p1.AddStat(new GameStat("G2", 10.0, 50));

            var p2 = new Player(2, "User2");
            p2.AddStat(new GameStat("G1", 25.0, 200));

            var p3 = new Player(3, "User3");
            p3.AddStat(new GameStat("G1", 3.0, 50));

            _manager.AddPlayer(p1);
            _manager.AddPlayer(p2);
            _manager.AddPlayer(p3);

            // Act
            _manager.SortByHoursPlayedDesc();
            var sorted = _manager.GetAllPlayers();

            // Assert
            Assert.AreEqual(2, sorted[0].Id); // User2: 25 hours
            Assert.AreEqual(1, sorted[1].Id); // User1: 15 hours
            Assert.AreEqual(3, sorted[2].Id); // User3: 3 hours
        }
    }
}
