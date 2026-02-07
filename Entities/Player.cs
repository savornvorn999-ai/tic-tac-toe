// ============================================================================
// Player.cs - Abstract player class
// Demonstrates: Inheritance, Abstraction, Encapsulation, IPlayable interface
// ============================================================================

using TicTacToe.Interfaces;

namespace TicTacToe.Entities
{
    /// <summary>
    /// Abstract base class for all player types.
    /// Inherits from GameEntity and implements IPlayable.
    /// </summary>
    public abstract class Player : GameEntity, IPlayable
    {
        // ---- Private fields (Encapsulation) ----
        private char _marker;
        private int _wins;
        private int _losses;
        private int _draws;

        // ---- Constructors (Overloading) ----

        /// <summary>
        /// Creates a new player with a name and marker.
        /// </summary>
        /// <param name="name">Player's display name.</param>
        /// <param name="marker">Player's marker ('X' or 'O').</param>
        protected Player(string name, char marker) : base(name)
        {
            if (marker != 'X' && marker != 'O')
                throw new ArgumentException("Marker must be 'X' or 'O'.", nameof(marker));

            _marker = marker;
            _wins = 0;
            _losses = 0;
            _draws = 0;
        }

        /// <summary>
        /// Creates a new player with a name, marker, and initial scores.
        /// </summary>
        protected Player(string name, char marker, int wins, int losses, int draws)
            : this(name, marker)
        {
            _wins = Math.Max(0, wins);
            _losses = Math.Max(0, losses);
            _draws = Math.Max(0, draws);
        }

        // ---- Properties (Encapsulation) ----

        /// <summary>
        /// Gets the player's marker symbol.
        /// </summary>
        public char Marker => _marker;

        /// <summary>
        /// Gets or sets the win count.
        /// </summary>
        public int Wins
        {
            get => _wins;
            set => _wins = Math.Max(0, value);
        }

        /// <summary>
        /// Gets or sets the loss count.
        /// </summary>
        public int Losses
        {
            get => _losses;
            set => _losses = Math.Max(0, value);
        }

        /// <summary>
        /// Gets or sets the draw count.
        /// </summary>
        public int Draws
        {
            get => _draws;
            set => _draws = Math.Max(0, value);
        }

        /// <summary>
        /// Gets the total number of games played.
        /// </summary>
        public int TotalGames => _wins + _losses + _draws;

        /// <summary>
        /// Gets the win rate as a percentage.
        /// </summary>
        public double WinRate => TotalGames > 0 ? (double)_wins / TotalGames * 100 : 0;

        // ---- Abstract members (Polymorphism) ----

        /// <summary>
        /// Whether the player is human-controlled. Overridden in derived classes.
        /// </summary>
        public abstract bool IsHuman { get; }

        /// <summary>
        /// Gets the next move for this player. Implemented differently for human vs AI.
        /// </summary>
        /// <param name="board">Current board state.</param>
        /// <returns>The index of the chosen cell (0-8).</returns>
        public abstract int GetMove(char[] board);

        // ---- Overridden members ----

        /// <summary>
        /// Description of this player entity.
        /// </summary>
        public override string Description =>
            $"{Name} ({Marker}) - W:{Wins} L:{Losses} D:{Draws}";

        /// <summary>
        /// Whether the player's scores are at default (zero).
        /// </summary>
        public override bool IsDefault => _wins == 0 && _losses == 0 && _draws == 0;

        /// <summary>
        /// Resets the player's score to zero.
        /// </summary>
        public override void Reset()
        {
            _wins = 0;
            _losses = 0;
            _draws = 0;
        }

        // ---- Methods ----

        /// <summary>
        /// Records a win for this player.
        /// </summary>
        public void RecordWin() => _wins++;

        /// <summary>
        /// Records a loss for this player.
        /// </summary>
        public void RecordLoss() => _losses++;

        /// <summary>
        /// Records a draw for this player.
        /// </summary>
        public void RecordDraw() => _draws++;

        /// <summary>
        /// Changes the player's marker symbol.
        /// </summary>
        public void SetMarker(char newMarker)
        {
            if (newMarker != 'X' && newMarker != 'O')
                throw new ArgumentException("Marker must be 'X' or 'O'.");
            _marker = newMarker;
        }

        /// <summary>
        /// Returns a formatted string representation of the player.
        /// </summary>
        public override string ToString()
        {
            return $"{Name} [{Marker}] | W:{Wins} L:{Losses} D:{Draws} | WinRate: {WinRate:F1}%";
        }
    }
}
