// ============================================================================
// ISaveable.cs - Interface for objects that support data persistence
// Demonstrates: Interface, Abstraction, Generic type constraint
// ============================================================================

namespace TicTacToe.Interfaces
{
    /// <summary>
    /// Defines the contract for data persistence operations.
    /// Supports saving and loading game data to/from files.
    /// </summary>
    /// <typeparam name="T">The type of data to persist.</typeparam>
    public interface ISaveable<T>
    {
        /// <summary>
        /// Saves the data to persistent storage.
        /// </summary>
        /// <param name="data">The data to save.</param>
        /// <param name="filePath">The file path for storage.</param>
        void Save(T data, string filePath);

        /// <summary>
        /// Loads data from persistent storage.
        /// </summary>
        /// <param name="filePath">The file path to load from.</param>
        /// <returns>The loaded data, or default if not found.</returns>
        T? Load(string filePath);
    }
}
