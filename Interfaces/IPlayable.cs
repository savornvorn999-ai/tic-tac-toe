// ============================================================================
// IPlayable.cs - Interface for playable game participants
// Demonstrates: Interface, Abstraction
// ============================================================================

namespace TicTacToe.Interfaces
{
    /// <summary>
    /// Defines the contract for any entity that can make moves in the game.
    /// This interface enforces polymorphic behavior across different player types.
    /// </summary>
    public interface IPlayable
    {
        /// <summary>
        /// Gets the player's display name.
        /// </summary>
        string Name { get; }

        /// <summary>
        /// Gets the marker symbol used by this player ('X' or 'O').
        /// </summary>
        char Marker { get; }

        /// <summary>
        /// Determines the next move for this player.
        /// </summary>
        /// <param name="board">The current state of the game board.</param>
        /// <returns>The index (0-8) of the chosen cell, or -1 if no move is possible.</returns>
        int GetMove(char[] board);

        /// <summary>
        /// Indicates whether this player is controlled by a human.
        /// </summary>
        bool IsHuman { get; }
    }
}
