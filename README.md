# Game Library Manager

A C# console application for managing game library and player statistics. This system allows tracking players, their gameplay statistics (hours played and high scores), and generating various reports.

## Table of Contents

- [Features](#features)
- [Project Structure](#project-structure)
- [Prerequisites](#prerequisites)
- [Getting Started](#getting-started)
- [Usage](#usage)
- [Architecture](#architecture)
- [Testing](#testing)
- [Data Persistence](#data-persistence)
- [Contributing](#contributing)
- [License](#license)

## Features

### Core Functionality

- **Player Management**: Add new players with unique IDs and usernames
- **Game Statistics Tracking**: Record gameplay statistics including hours played and high scores
- **Player Search**: Search players by ID (binary search) or username (linear search)
- **Statistics Updates**: Update existing game statistics or add new ones
- **Reports Generation**:
  - Top Scores Report: Players ranked by total high scores
  - Most Active Players Report: Players ranked by total hours played
- **Data Persistence**: All data saved to JSON file for persistence across sessions
- **Logging**: Comprehensive logging of all operations to text file

### Technical Features

- Object-Oriented Programming (OOP) principles
- SOLID design principles
- Dependency injection
- Generic interfaces for storage and logging
- Binary search algorithm for efficient player lookup
- Bubble sort algorithm for report generation
- Comprehensive unit testing with NUnit

## Project Structure

```
GameLibraryManager/
├── GameLibraryManager/              # Main application
│   ├── Core/
│   │   └── PlayerManager.cs         # Core business logic
│   ├── Models/
│   │   ├── Player.cs                # Player entity
│   │   └── GameStat.cs              # Game statistics entity
│   ├── Services/
│   │   ├── IStorage.cs              # Storage interface
│   │   ├── JsonStorage.cs           # JSON storage implementation
│   │   ├── ILogger.cs               # Logger interface
│   │   └── FileLogger.cs            # File logger implementation
│   ├── Program.cs                   # Application entry point
│   └── GameLibraryManager.csproj    # Project file
├── GameLibraryManager.Tests/        # Unit tests
│   ├── PlayerTests.cs               # Player model tests
│   ├── ManagerTests.cs              # PlayerManager tests
│   └── GameLibraryManager.Tests.csproj
└── README.md                        # This file
```

## Prerequisites

- .NET 8.0 SDK or later
- Visual Studio 2022 or later (recommended) or Visual Studio Code
- NUnit 3.x (for running tests)

## Getting Started

### Clone or Download

1. Clone the repository or download the source code
2. Open the solution file `GameLibraryManager.slnx` in Visual Studio

### Build the Project

#### Using Visual Studio

1. Open `GameLibraryManager.slnx`
2. Build > Build Solution (Ctrl+Shift+B)

#### Using Command Line

```bash
cd GameLibraryManager
dotnet build
```

### Run the Application

#### Using Visual Studio

1. Set `GameLibraryManager` as the startup project
2. Press F5 or click Start

#### Using Command Line

```bash
cd GameLibraryManager
dotnet run
```

## Usage

### Main Menu

When you run the application, you will see the following menu:

```
=== Game Library & Player Stats Manager ===
1. Add Player
2. Add Game Stat to Player
3. Update Game Stat for Player
4. Search Player by ID
5. Search Player by Username
6. View All Players
7. View Top Scores Report
8. View Most Active Players Report
9. Exit
```

### Example Workflow

#### 1. Add a Player

```
Select an option: 1
Enter Player ID: 101
Enter Username: GamerPro
```

#### 2. Add Game Statistics

```
Select an option: 2
Enter Player ID: 101
Enter Game Name: Minecraft
Enter Hours Played: 45.5
Enter High Score: 1200
```

#### 3. Update Game Statistics

```
Select an option: 3
Enter Player ID: 101
Enter Game Name: Minecraft
Enter New Hours Played: 65.5
Enter New High Score: 1850
```

Note: If the game exists, it updates the values. If not, it adds a new game stat.

#### 4. View Most Active Players Report

```
Select an option: 8
Enter number of top players to display (0 for all): 5
```

Output:
```
Most Active Players by Total Hours Played:
============================================
1. PlayerOne: 125.50 hours
2. GamerPro: 98.75 hours
3. NoobMaster: 87.25 hours
```

#### 5. View Top Scores Report

```
Select an option: 7
```

Output:
```
Top Players by Total High Score:
PlayerOne: 5000 points
GamerPro: 3700 points
```

## Architecture

### Design Patterns

- **Dependency Injection**: Services are injected into PlayerManager
- **Repository Pattern**: Storage abstraction through IStorage interface
- **Strategy Pattern**: Interchangeable storage and logging implementations

### Key Components

#### PlayerManager

Core business logic class that manages:
- Player CRUD operations
- Game statistics management
- Search algorithms (binary and linear)
- Sorting algorithms (bubble sort)
- Report generation

#### Models

- **Player**: Represents a player with ID, username, and list of game stats
- **GameStat**: Represents statistics for a single game (name, hours, score)

#### Services

- **IStorage<T>**: Generic interface for data persistence
- **JsonStorage<T>**: JSON file-based storage implementation
- **ILogger**: Interface for logging operations
- **FileLogger**: Text file-based logger implementation

### Algorithms

- **Binary Search**: O(log n) search for players by ID
- **Linear Search**: O(n) search for players by username
- **Bubble Sort**: O(n²) sorting for reports (by score or hours)

## Testing

### Run All Tests

#### Using Visual Studio

1. Test > Run All Tests (Ctrl+R, A)
2. View results in Test Explorer

#### Using Command Line

```bash
cd GameLibraryManager
dotnet test
```

### Test Coverage

The project includes 17 unit tests covering:

- Player model operations (7 tests)
  - Initialization
  - Adding stats
  - Updating stats (existing and new games)
  - Case-insensitive updates
  - Total hours calculation

- PlayerManager operations (10 tests)
  - Adding players
  - Binary search by ID
  - Linear search by username
  - Sorting by score
  - Sorting by hours played
  - Updating game stats
  - Most active players report
  - Error handling

### Test Results

All tests pass successfully:
```
Passed!  - Failed: 0, Passed: 17, Skipped: 0, Total: 17
```

## Data Persistence

### Files Generated

The application creates two files in the application directory:

#### players.json

Stores all player data in JSON format:

```json
[
  {
    "Id": 101,
    "Username": "GamerPro",
    "Stats": [
      {
        "GameName": "Minecraft",
        "HoursPlayed": 65.5,
        "HighScore": 1850
      }
    ]
  }
]
```

#### log.txt

Records all operations:

```
Player added: GamerPro (ID: 101)
Stat added for player GamerPro: Minecraft
Stat updated for player GamerPro: Minecraft - 65.5 hrs, Score: 1850
Players sorted by total hours played (descending).
```

### Data Persistence Behavior

- Data is automatically saved after each operation
- Data is loaded when the application starts
- Deleting `players.json` resets all data
- Deleting `log.txt` clears the log history

## Error Handling

The application handles various error scenarios:

- **Invalid Player ID**: Throws `KeyNotFoundException` with descriptive message
- **Duplicate Player ID**: Throws `InvalidOperationException` when adding
- **Invalid Input Format**: Validates and prompts for correct input
- **Empty Username**: Prevents creation of players with empty usernames
- **File I/O Errors**: Gracefully handles file access issues

## Code Quality

### Best Practices

- SOLID principles adherence
- Separation of concerns
- Interface-based design
- Comprehensive XML documentation
- Consistent naming conventions
- Proper exception handling
- Unit test coverage

### Performance Considerations

- Binary search for O(log n) player lookup by ID
- Sorted list maintained for efficient searching
- Minimal file I/O operations
- Efficient data structures (List<T>)

## Future Enhancements

Potential improvements for future versions:

- Database integration (SQL Server, SQLite)
- RESTful API for remote access
- Web-based user interface
- Player achievements and badges
- Multiplayer game statistics
- Advanced reporting and analytics
- Export to CSV/Excel
- Player profile pictures
- Game categories and genres

## Troubleshooting

### Common Issues

**Issue**: Application won't start
- **Solution**: Ensure .NET 8.0 SDK is installed

**Issue**: Tests fail to run
- **Solution**: Restore NuGet packages (dotnet restore)

**Issue**: Data not persisting
- **Solution**: Check write permissions in application directory

**Issue**: Player not found after adding
- **Solution**: Verify unique player IDs are used

## Version History

### Version 1.1.0 (Current)
- Added Update Game Stat functionality
- Added Most Active Players Report
- Enhanced player statistics tracking
- Added 11 new unit tests
- Improved documentation

### Version 1.0.0
- Initial release
- Basic player management
- Game statistics tracking
- Top scores report
- JSON persistence
- File logging

## Contributing

Contributions are welcome! Please follow these guidelines:

1. Fork the repository
2. Create a feature branch
3. Write unit tests for new features
4. Ensure all tests pass
5. Follow existing code style
6. Submit a pull request

## License

This project is provided as-is for educational purposes.

## Contact

For questions or support, please refer to the project documentation or create an issue in the repository.

---

**Built with C# and .NET 8.0**
