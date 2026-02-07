// ============================================================================
// HumanPlayer.cs - Human-controlled player
// Demonstrates: Inheritance, Polymorphism, Method Overriding
// ============================================================================

namespace TicTacToe.Entities
{
    /// <summary>
    /// Represents a human-controlled player.
    /// Inherits from Player and overrides GetMove (move comes from UI click).
    /// </summary>
    public class HumanPlayer : Player
    {
        // Stores the move selected by the human player via the UI
        private int _selectedMove = -1;

        // ---- Constructors (Overloading) ----

        /// <summary>
        /// Creates a human player with name and marker.
        /// </summary>
        public HumanPlayer(string name, char marker)
            : base(name, marker)
        {
        }

        /// <summary>
        /// Creates a human player with name, marker, and existing scores.
        /// </summary>
        public HumanPlayer(string name, char marker, int wins, int losses, int draws)
            : base(name, marker, wins, losses, draws)
        {
        }

        // ---- Properties ----

        /// <summary>
        /// Human players are always human-controlled.
        /// </summary>
        public override bool IsHuman => true;

        // ---- Methods ----

        /// <summary>
        /// Sets the move selected by the human player from the UI.
        /// </summary>
        /// <param name="cellIndex">The index of the cell clicked (0-8).</param>
        public void SelectMove(int cellIndex)
        {
            if (cellIndex < 0 || cellIndex > 8)
                throw new ArgumentOutOfRangeException(nameof(cellIndex),
                    "Cell index must be between 0 and 8.");

            _selectedMove = cellIndex;
        }

        /// <summary>
        /// Returns the move selected by the human via the UI.
        /// For human players, this returns the cell index set by SelectMove().
        /// </summary>
        /// <param name="board">Current board state (not used for human players).</param>
        /// <returns>The selected cell index, or -1 if no move selected.</returns>
        public override int GetMove(char[] board)
        {
            int move = _selectedMove;
            _selectedMove = -1; // Reset after retrieving
            return move;
        }
    }
}
