# Tic Tac Toe - Advanced OOP C# Game

A desktop Tic Tac Toe game built with C# and Windows Forms, demonstrating advanced Object-Oriented Programming principles.

**Course:** Advanced OOP C# Programming II  
**University:** BELTEI International University  
**Framework:** .NET 8.0 / Windows Forms

---

## Game Description

This is a fully-featured Tic Tac Toe game with:
- **Player vs Player** mode (local multiplayer)
- **Player vs Computer** mode with 3 AI difficulty levels (Easy, Medium, Hard)
- Score tracking and persistence (saved to JSON)
- Modern dark-themed UI with hover effects and animations
- Game timer tracking
- Round-based gameplay with cumulative scores

---

## Controls & Rules

### How to Play
1. Launch the application
2. Choose a game mode (Player vs Player or Player vs Computer)
3. Enter player names
4. Select difficulty level (for Player vs Computer mode)
5. Click **START GAME**
6. Click on any empty cell to place your marker
7. First player to get 3 in a row (horizontally, vertically, or diagonally) wins!

### Controls
- **Mouse Click** - Place your marker on an empty cell
- **New Round** - Start a new round (keeps scores)
- **Restart** - Reset all scores and start fresh
- **Main Menu** - Return to the setup screen

### Game Rules
- Player 1 always plays as **X** and goes first
- Player 2 (or Computer) plays as **O**
- Players take turns placing their marker
- The first to align 3 markers wins the round
- If all 9 cells are filled with no winner, it's a draw

---

## Setup Instructions

### Prerequisites
- Windows 10/11
- .NET 8.0 SDK ([Download](https://dotnet.microsoft.com/download/dotnet/8.0))

### Build & Run
```bash
# Navigate to the project folder
cd TicTacToe

# Build the project
dotnet build

# Run the game
dotnet run
```

### Publish as Executable (.exe)
```bash
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```
The `.exe` will be in `bin/Release/net8.0-windows/win-x64/publish/`

---

## Project Architecture

```
TicTacToe/
|-- Program.cs                    # Application entry point
|-- TicTacToe.csproj             # Project configuration
|
|-- Interfaces/                   # Interface contracts
|   |-- IPlayable.cs             # Player move contract
|   |-- IResettable.cs           # Reset behavior contract
|   |-- ISaveable.cs             # Data persistence contract (generic)
|
|-- Entities/                     # Game entities (data models)
|   |-- GameEntity.cs            # Abstract base class for all entities
|   |-- Player.cs                # Abstract player class
|   |-- HumanPlayer.cs           # Human-controlled player
|   |-- ComputerPlayer.cs        # AI player with Minimax algorithm
|   |-- Cell.cs                  # Board cell entity
|   |-- ScoreRecord.cs           # Score data model for persistence
|
|-- Core/                         # Game engine & logic
|   |-- GameState.cs             # Game state & mode enumerations
|   |-- GameBoard.cs             # Board state management
|   |-- GameEngine.cs            # Main game logic controller
|
|-- Data/                         # Data persistence layer
|   |-- ScoreManager.cs          # JSON score save/load with LINQ
|
|-- UI/                           # User interface layer
|   |-- MainForm.cs              # Main game window (WinForms)
|
|-- README.md                    # This file
```

---

## OOP Concepts Demonstrated

### Core OOP Principles
| Concept | Where Used |
|---------|-----------|
| **Classes & Objects** | All entity classes (Player, Cell, GameBoard, etc.) |
| **Encapsulation** | Private fields with public properties throughout all classes |
| **Inheritance** | `GameEntity -> Player -> HumanPlayer / ComputerPlayer`, `GameEntity -> Cell` |
| **Polymorphism** | `GetMove()` behaves differently in HumanPlayer vs ComputerPlayer |
| **Abstraction** | `GameEntity` (abstract class), `Player` (abstract class) |
| **Interfaces** | `IPlayable`, `IResettable`, `ISaveable<T>` |
| **Method Overloading** | Multiple constructors in Player, HumanPlayer, ComputerPlayer, ScoreRecord |
| **Method Overriding** | `ToString()`, `GetMove()`, `Reset()`, `Description`, `IsDefault` |

### Advanced OOP Features
| Feature | Where Used |
|---------|-----------|
| **Abstract base class** | `GameEntity` - base for all game objects |
| **Interfaces** | `IPlayable` for players, `IResettable` for resetable objects, `ISaveable<T>` for persistence |
| **Inheritance hierarchy** | `GameEntity -> Player -> HumanPlayer/ComputerPlayer` |
| **Polymorphism for actions** | `GetMove()` - human returns UI input, AI returns Minimax result |
| **Event handling** | `GameStateChanged`, `MoveMade`, `TurnChanged` custom events |
| **LINQ** | Score queries in `ScoreManager` and `GameBoard.GetAvailableMoves()` |
| **Generic collections** | `List<ScoreRecord>`, `Dictionary<string, int>`, `List<int>` |
| **Generic interfaces** | `ISaveable<T>` - type-safe data persistence |

### Additional Patterns
- **Separation of Concerns** - UI, Logic, Data layers are independent
- **Event-Driven Architecture** - Engine fires events, UI subscribes
- **Minimax Algorithm** - AI decision-making with game tree evaluation
- **JSON Serialization** - Score persistence with `System.Text.Json`
- **Exception Handling** - `try-catch-finally` blocks throughout with user-friendly messages

---

## AI Difficulty Levels

| Level | Strategy |
|-------|----------|
| **Easy** | Makes completely random valid moves |
| **Medium** | 50% chance of optimal move, 50% random |
| **Hard** | Uses Minimax algorithm - **unbeatable** |

---

## Data Storage

Player scores are automatically saved to a JSON file:
- **Location:** `%APPDATA%/TicTacToe/scores.json`
- **Format:** JSON with player name, wins, losses, draws, win rate
- **Persistence:** Scores are loaded on game start and saved after each round

---

## Team Member Roles

| Member | Role |
|--------|------|
| [Name 1] | Project Lead / Game Logic Developer |
| [Name 2] | UI/UX Designer / Frontend Developer |
| [Name 3] | Data Layer / Score System Developer |
| [Name 4] | AI Developer / Testing & Documentation |

*Update the table above with your actual team members and roles.*
