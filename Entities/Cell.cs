// ============================================================================
// Cell.cs - Represents a single cell on the Tic Tac Toe board
// Demonstrates: Inheritance, Encapsulation, IResettable
// ============================================================================

namespace TicTacToe.Entities
{
    /// <summary>
    /// Represents a single cell on the game board.
    /// Inherits from GameEntity and can be marked by a player.
    /// </summary>
    public class Cell : GameEntity
    {
        // ---- Private fields (Encapsulation) ----
        private int _position;
        private char _marker;
        private bool _isOccupied;

        // ---- Constructor ----

        /// <summary>
        /// Creates a new cell at the specified board position.
        /// </summary>
        /// <param name="position">The position index (0-8) on the board.</param>
        public Cell(int position) : base($"Cell_{position}")
        {
            if (position < 0 || position > 8)
                throw new ArgumentOutOfRangeException(nameof(position),
                    "Position must be between 0 and 8.");

            _position = position;
            _marker = '\0';
            _isOccupied = false;
        }

        // ---- Properties (Encapsulation) ----

        /// <summary>
        /// Gets the position index of this cell on the board.
        /// </summary>
        public int Position => _position;

        /// <summary>
        /// Gets the marker placed in this cell ('\0' if empty).
        /// </summary>
        public char Marker => _marker;

        /// <summary>
        /// Gets whether this cell is occupied by a marker.
        /// </summary>
        public bool IsOccupied => _isOccupied;

        /// <summary>
        /// Gets the row index (0-2) of this cell.
        /// </summary>
        public int Row => _position / 3;

        /// <summary>
        /// Gets the column index (0-2) of this cell.
        /// </summary>
        public int Column => _position % 3;

        // ---- Overridden members ----

        /// <summary>
        /// Description of this cell.
        /// </summary>
        public override string Description =>
            _isOccupied ? $"Cell [{Row},{Column}] = {_marker}" : $"Cell [{Row},{Column}] = Empty";

        /// <summary>
        /// Whether the cell is in its default (empty) state.
        /// </summary>
        public override bool IsDefault => !_isOccupied;

        // ---- Methods ----

        /// <summary>
        /// Places a marker in this cell.
        /// </summary>
        /// <param name="marker">The marker to place ('X' or 'O').</param>
        /// <exception cref="InvalidOperationException">Thrown if the cell is already occupied.</exception>
        public void Place(char marker)
        {
            if (_isOccupied)
                throw new InvalidOperationException($"Cell at position {_position} is already occupied.");

            if (marker != 'X' && marker != 'O')
                throw new ArgumentException("Marker must be 'X' or 'O'.", nameof(marker));

            _marker = marker;
            _isOccupied = true;
        }

        /// <summary>
        /// Resets the cell to its empty state.
        /// </summary>
        public override void Reset()
        {
            _marker = '\0';
            _isOccupied = false;
        }

        /// <summary>
        /// Returns a string representation of this cell.
        /// </summary>
        public override string ToString()
        {
            return _isOccupied ? _marker.ToString() : " ";
        }
    }
}
