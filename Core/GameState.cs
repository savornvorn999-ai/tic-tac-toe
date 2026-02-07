// ============================================================================
// GameState.cs - Enums for game state management
// Demonstrates: Enums, Clean code organization
// ============================================================================

namespace TicTacToe.Core
{
    /// <summary>
    /// Represents the current state of the game.
    /// </summary>
    public enum GameState
    {
        /// <summary>Game has not started yet.</summary>
        NotStarted,

        /// <summary>Game is currently in progress.</summary>
        InProgress,

        /// <summary>Game is paused.</summary>
        Paused,

        /// <summary>Player X has won.</summary>
        WinX,

        /// <summary>Player O has won.</summary>
        WinO,

        /// <summary>The game ended in a draw.</summary>
        Draw
    }

    /// <summary>
    /// Represents the game mode.
    /// </summary>
    public enum GameMode
    {
        /// <summary>Player vs Player (local).</summary>
        PlayerVsPlayer,

        /// <summary>Player vs Computer AI.</summary>
        PlayerVsComputer
    }
}
