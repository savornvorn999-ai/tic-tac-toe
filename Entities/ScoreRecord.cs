// ============================================================================
// ScoreRecord.cs - Data model for score persistence
// Demonstrates: Encapsulation, Classes & Objects, Serialization support
// ============================================================================

using System.Text.Json.Serialization;

namespace TicTacToe.Entities
{
    /// <summary>
    /// Represents a single score record for data persistence.
    /// Used for saving/loading player scores to/from JSON files.
    /// </summary>
    public class ScoreRecord
    {
        // ---- Properties with JSON serialization support ----

        [JsonPropertyName("playerName")]
        public string PlayerName { get; set; } = string.Empty;

        [JsonPropertyName("marker")]
        public char Marker { get; set; }

        [JsonPropertyName("wins")]
        public int Wins { get; set; }

        [JsonPropertyName("losses")]
        public int Losses { get; set; }

        [JsonPropertyName("draws")]
        public int Draws { get; set; }

        [JsonPropertyName("totalGames")]
        public int TotalGames => Wins + Losses + Draws;

        [JsonPropertyName("winRate")]
        public double WinRate => TotalGames > 0 ? (double)Wins / TotalGames * 100 : 0;

        [JsonPropertyName("lastPlayed")]
        public DateTime LastPlayed { get; set; } = DateTime.Now;

        [JsonPropertyName("isHuman")]
        public bool IsHuman { get; set; } = true;

        // ---- Constructors (Overloading) ----

        /// <summary>
        /// Default constructor for JSON deserialization.
        /// </summary>
        public ScoreRecord() { }

        /// <summary>
        /// Creates a score record from a player entity.
        /// </summary>
        /// <param name="player">The player to create a record from.</param>
        public ScoreRecord(Player player)
        {
            PlayerName = player.Name;
            Marker = player.Marker;
            Wins = player.Wins;
            Losses = player.Losses;
            Draws = player.Draws;
            IsHuman = player.IsHuman;
            LastPlayed = DateTime.Now;
        }

        /// <summary>
        /// Creates a score record with explicit values.
        /// </summary>
        public ScoreRecord(string name, char marker, int wins, int losses, int draws, bool isHuman)
        {
            PlayerName = name;
            Marker = marker;
            Wins = wins;
            Losses = losses;
            Draws = draws;
            IsHuman = isHuman;
            LastPlayed = DateTime.Now;
        }

        // ---- Methods ----

        /// <summary>
        /// Returns a formatted display string for the score record.
        /// </summary>
        public override string ToString()
        {
            return $"{PlayerName} ({Marker}): W={Wins} L={Losses} D={Draws} | WinRate: {WinRate:F1}%";
        }
    }

    /// <summary>
    /// Container for multiple score records, used for JSON serialization.
    /// Demonstrates: Generic collections (List)
    /// </summary>
    public class ScoreData
    {
        [JsonPropertyName("scores")]
        public List<ScoreRecord> Scores { get; set; } = new List<ScoreRecord>();

        [JsonPropertyName("lastUpdated")]
        public DateTime LastUpdated { get; set; } = DateTime.Now;
    }
}
