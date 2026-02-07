// ============================================================================
// ComputerPlayer.cs - AI-controlled player with Minimax algorithm
// Demonstrates: Inheritance, Polymorphism, Method Overriding, Encapsulation
// ============================================================================

namespace TicTacToe.Entities
{
    /// <summary>
    /// Represents an AI-controlled player with configurable difficulty.
    /// Uses the Minimax algorithm for optimal play at higher difficulties.
    /// </summary>
    public class ComputerPlayer : Player
    {
        // ---- Private fields ----
        private readonly Random _random = new Random();
        private DifficultyLevel _difficulty;

        // ---- Enum for difficulty ----

        /// <summary>
        /// Defines AI difficulty levels.
        /// </summary>
        public enum DifficultyLevel
        {
            Easy,       // Random moves
            Medium,     // Mix of random and optimal
            Hard        // Minimax (unbeatable)
        }

        // ---- Constructors (Overloading) ----

        /// <summary>
        /// Creates an AI player with name, marker, and difficulty.
        /// </summary>
        public ComputerPlayer(string name, char marker, DifficultyLevel difficulty = DifficultyLevel.Medium)
            : base(name, marker)
        {
            _difficulty = difficulty;
        }

        /// <summary>
        /// Creates an AI player with name, marker, difficulty, and existing scores.
        /// </summary>
        public ComputerPlayer(string name, char marker, DifficultyLevel difficulty,
            int wins, int losses, int draws)
            : base(name, marker, wins, losses, draws)
        {
            _difficulty = difficulty;
        }

        // ---- Properties ----

        /// <summary>
        /// Computer players are not human-controlled.
        /// </summary>
        public override bool IsHuman => false;

        /// <summary>
        /// Gets or sets the difficulty level.
        /// </summary>
        public DifficultyLevel Difficulty
        {
            get => _difficulty;
            set => _difficulty = value;
        }

        // ---- AI Move Logic (Polymorphism - overrides Player.GetMove) ----

        /// <summary>
        /// Determines the best move based on the current difficulty level.
        /// </summary>
        /// <param name="board">Current board state.</param>
        /// <returns>The index of the chosen cell (0-8).</returns>
        public override int GetMove(char[] board)
        {
            if (board == null || board.Length != 9)
                throw new ArgumentException("Board must have exactly 9 cells.");

            return _difficulty switch
            {
                DifficultyLevel.Easy => GetRandomMove(board),
                DifficultyLevel.Medium => GetMediumMove(board),
                DifficultyLevel.Hard => GetBestMove(board),
                _ => GetRandomMove(board)
            };
        }

        // ---- Private helper methods ----

        /// <summary>
        /// Makes a random valid move (Easy difficulty).
        /// </summary>
        private int GetRandomMove(char[] board)
        {
            var availableMoves = new List<int>();
            for (int i = 0; i < 9; i++)
            {
                if (board[i] == '\0' || board[i] == ' ')
                    availableMoves.Add(i);
            }

            return availableMoves.Count > 0
                ? availableMoves[_random.Next(availableMoves.Count)]
                : -1;
        }

        /// <summary>
        /// Mix of random and optimal moves (Medium difficulty).
        /// 50% chance of making the optimal move.
        /// </summary>
        private int GetMediumMove(char[] board)
        {
            // 50% chance to play optimally
            if (_random.NextDouble() < 0.5)
                return GetBestMove(board);
            else
                return GetRandomMove(board);
        }

        /// <summary>
        /// Uses the Minimax algorithm to find the optimal move (Hard difficulty).
        /// </summary>
        private int GetBestMove(char[] board)
        {
            int bestScore = int.MinValue;
            int bestMove = -1;
            char opponentMarker = Marker == 'X' ? 'O' : 'X';

            for (int i = 0; i < 9; i++)
            {
                if (board[i] == '\0' || board[i] == ' ')
                {
                    board[i] = Marker;
                    int score = Minimax(board, 0, false, Marker, opponentMarker);
                    board[i] = '\0';

                    if (score > bestScore)
                    {
                        bestScore = score;
                        bestMove = i;
                    }
                }
            }

            return bestMove;
        }

        /// <summary>
        /// Minimax algorithm for determining the optimal move.
        /// Recursively evaluates all possible game states.
        /// </summary>
        /// <param name="board">Current board state.</param>
        /// <param name="depth">Current recursion depth.</param>
        /// <param name="isMaximizing">True if maximizing player's turn.</param>
        /// <param name="aiMarker">The AI's marker.</param>
        /// <param name="humanMarker">The opponent's marker.</param>
        /// <returns>The score of the optimal move.</returns>
        private int Minimax(char[] board, int depth, bool isMaximizing,
            char aiMarker, char humanMarker)
        {
            // Check terminal states
            if (CheckWin(board, aiMarker))
                return 10 - depth;
            if (CheckWin(board, humanMarker))
                return depth - 10;
            if (IsBoardFull(board))
                return 0;

            if (isMaximizing)
            {
                int bestScore = int.MinValue;
                for (int i = 0; i < 9; i++)
                {
                    if (board[i] == '\0' || board[i] == ' ')
                    {
                        board[i] = aiMarker;
                        int score = Minimax(board, depth + 1, false, aiMarker, humanMarker);
                        board[i] = '\0';
                        bestScore = Math.Max(score, bestScore);
                    }
                }
                return bestScore;
            }
            else
            {
                int bestScore = int.MaxValue;
                for (int i = 0; i < 9; i++)
                {
                    if (board[i] == '\0' || board[i] == ' ')
                    {
                        board[i] = humanMarker;
                        int score = Minimax(board, depth + 1, true, aiMarker, humanMarker);
                        board[i] = '\0';
                        bestScore = Math.Min(score, bestScore);
                    }
                }
                return bestScore;
            }
        }

        /// <summary>
        /// Checks if the specified marker has won.
        /// </summary>
        private static bool CheckWin(char[] board, char marker)
        {
            // Win patterns: rows, columns, diagonals
            int[,] winPatterns = {
                { 0, 1, 2 }, { 3, 4, 5 }, { 6, 7, 8 }, // Rows
                { 0, 3, 6 }, { 1, 4, 7 }, { 2, 5, 8 }, // Columns
                { 0, 4, 8 }, { 2, 4, 6 }                // Diagonals
            };

            for (int i = 0; i < winPatterns.GetLength(0); i++)
            {
                if (board[winPatterns[i, 0]] == marker &&
                    board[winPatterns[i, 1]] == marker &&
                    board[winPatterns[i, 2]] == marker)
                    return true;
            }

            return false;
        }

        /// <summary>
        /// Checks if the board is completely filled.
        /// </summary>
        private static bool IsBoardFull(char[] board)
        {
            for (int i = 0; i < 9; i++)
            {
                if (board[i] == '\0' || board[i] == ' ')
                    return false;
            }
            return true;
        }
    }
}
