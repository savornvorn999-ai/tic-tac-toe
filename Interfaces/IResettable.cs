// ============================================================================
// IResettable.cs - Interface for objects that can be reset to initial state
// Demonstrates: Interface, Abstraction
// ============================================================================

namespace TicTacToe.Interfaces
{
    /// <summary>
    /// Defines the contract for any game object that can be reset.
    /// Used by GameBoard, GameEngine, and ScoreManager.
    /// </summary>
    public interface IResettable
    {
        /// <summary>
        /// Resets the object to its initial/default state.
        /// </summary>
        void Reset();

        /// <summary>
        /// Indicates whether the object is currently in its default state.
        /// </summary>
        bool IsDefault { get; }
    }
}
