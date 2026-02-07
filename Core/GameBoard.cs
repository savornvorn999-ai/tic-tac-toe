// ============================================================================
// GameBoard.cs - Manages the game board state
// Demonstrates: Encapsulation, IResettable, Generic Collections, LINQ
// ============================================================================

using TicTacToe.Entities;
using TicTacToe.Interfaces;

namespace TicTacToe.Core
{
    /// <summary>
    /// Manages the Tic Tac Toe game board, including cell states and win detection.
    /// </summary>
    public class GameBoard : IResettable
    {
        // ---- Constants ----
        public const int BoardSize = 3;
        public const int TotalCells = BoardSize * BoardSize;

        // ---- Private fields (Encapsulation) ----
        private readonly Cell[] _cells;
        private int _moveCount;

        // Win pattern definitions (rows, columns, diagonals)
        private static readonly int[,] WinPatterns = {
            { 0, 1, 2 }, { 3, 4, 5 }, { 6, 7, 8 }, // Rows
            { 0, 3, 6 }, { 1, 4, 7 }, { 2, 5, 8 }, // Columns
            { 0, 4, 8 }, { 2, 4, 6 }                // Diagonals
        };

        // ---- Constructor ----

        /// <summary>
        /// Initializes a new empty game board with 9 cells.
        /// </summary>
        public GameBoard()
        {
            _cells = new Cell[TotalCells];
            for (int i = 0; i < TotalCells; i++)
            {
                _cells[i] = new Cell(i);
            }
            _moveCount = 0;
        }

        // ---- Properties ----

        /// <summary>
        /// Gets the total number of moves made so far.
        /// </summary>
        public int MoveCount => _moveCount;

        /// <summary>
        /// Gets whether the board is completely full.
        /// </summary>
        public bool IsFull => _moveCount >= TotalCells;

        /// <summary>
        /// Gets whether the board is in its default empty state.
        /// </summary>
        public bool IsDefault => _moveCount == 0;

        /// <summary>
        /// Gets the cell at the specified index.
        /// </summary>
        /// <param name="index">Cell index (0-8).</param>
        public Cell this[int index]
        {
            get
            {
                if (index < 0 || index >= TotalCells)
                    throw new IndexOutOfRangeException($"Cell index must be 0-{TotalCells - 1}.");
                return _cells[index];
            }
        }

        // ---- Methods ----

        /// <summary>
        /// Places a marker at the specified position.
        /// </summary>
        /// <param name="position">The cell position (0-8).</param>
        /// <param name="marker">The marker to place ('X' or 'O').</param>
        /// <returns>True if the move was successful, false if the cell is occupied.</returns>
        public bool PlaceMarker(int position, char marker)
        {
            try
            {
                if (position < 0 || position >= TotalCells)
                    return false;

                if (_cells[position].IsOccupied)
                    return false;

                _cells[position].Place(marker);
                _moveCount++;
                return true;
            }
            catch (InvalidOperationException)
            {
                return false;
            }
        }

        /// <summary>
        /// Checks if a specific cell is available for a move.
        /// </summary>
        /// <param name="position">The cell position (0-8).</param>
        /// <returns>True if the cell is empty and valid.</returns>
        public bool IsCellAvailable(int position)
        {
            if (position < 0 || position >= TotalCells)
                return false;
            return !_cells[position].IsOccupied;
        }

        /// <summary>
        /// Checks if the specified marker has a winning combination.
        /// </summary>
        /// <param name="marker">The marker to check ('X' or 'O').</param>
        /// <returns>True if the marker has won.</returns>
        public bool CheckWin(char marker)
        {
            for (int i = 0; i < WinPatterns.GetLength(0); i++)
            {
                if (_cells[WinPatterns[i, 0]].Marker == marker &&
                    _cells[WinPatterns[i, 1]].Marker == marker &&
                    _cells[WinPatterns[i, 2]].Marker == marker)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Gets the winning line indices if a win exists for the specified marker.
        /// </summary>
        /// <param name="marker">The marker to check.</param>
        /// <returns>Array of 3 winning cell indices, or null if no win.</returns>
        public int[]? GetWinningLine(char marker)
        {
            for (int i = 0; i < WinPatterns.GetLength(0); i++)
            {
                if (_cells[WinPatterns[i, 0]].Marker == marker &&
                    _cells[WinPatterns[i, 1]].Marker == marker &&
                    _cells[WinPatterns[i, 2]].Marker == marker)
                {
                    return new int[] {
                        WinPatterns[i, 0],
                        WinPatterns[i, 1],
                        WinPatterns[i, 2]
                    };
                }
            }
            return null;
        }

        /// <summary>
        /// Gets the current board state as a char array.
        /// Useful for AI move calculations.
        /// </summary>
        /// <returns>A char array representing the board state.</returns>
        public char[] GetBoardState()
        {
            char[] state = new char[TotalCells];
            for (int i = 0; i < TotalCells; i++)
            {
                state[i] = _cells[i].IsOccupied ? _cells[i].Marker : '\0';
            }
            return state;
        }

        /// <summary>
        /// Gets all available (empty) cell positions using LINQ.
        /// </summary>
        /// <returns>List of available cell indices.</returns>
        public List<int> GetAvailableMoves()
        {
            // Demonstrates LINQ usage
            return _cells
                .Where(c => !c.IsOccupied)
                .Select(c => c.Position)
                .ToList();
        }

        /// <summary>
        /// Resets the board to its initial empty state.
        /// </summary>
        public void Reset()
        {
            foreach (var cell in _cells)
            {
                cell.Reset();
            }
            _moveCount = 0;
        }

        /// <summary>
        /// Returns a formatted string representation of the board.
        /// </summary>
        public override string ToString()
        {
            return string.Format(
                " {0} | {1} | {2}\n-----------\n {3} | {4} | {5}\n-----------\n {6} | {7} | {8}",
                _cells[0], _cells[1], _cells[2],
                _cells[3], _cells[4], _cells[5],
                _cells[6], _cells[7], _cells[8]);
        }
    }
}
