// ============================================================================
// ScoreManager.cs - Manages score persistence with JSON file handling
// Demonstrates: ISaveable interface, LINQ, Generic Collections, 
//               Exception Handling, File I/O
// ============================================================================

using System.Text.Json;
using System.Text.Json.Serialization;
using TicTacToe.Entities;
using TicTacToe.Interfaces;

namespace TicTacToe.Data
{
    /// <summary>
    /// Manages saving and loading player scores to/from JSON files.
    /// Implements ISaveable for data persistence and uses LINQ for queries.
    /// </summary>
    public class ScoreManager : ISaveable<ScoreData>
    {
        // ---- Private fields ----
        private readonly string _defaultFilePath;
        private ScoreData _scoreData;
        private readonly JsonSerializerOptions _jsonOptions;

        // ---- Constructor ----

        /// <summary>
        /// Creates a new ScoreManager with default file path.
        /// </summary>
        public ScoreManager()
        {
            // Store scores in the application's data directory
            string appDataPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "TicTacToe");

            // Ensure directory exists
            try
            {
                if (!Directory.Exists(appDataPath))
                    Directory.CreateDirectory(appDataPath);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Could not create data directory: {ex.Message}");
                appDataPath = AppDomain.CurrentDomain.BaseDirectory;
            }

            _defaultFilePath = Path.Combine(appDataPath, "scores.json");

            _jsonOptions = new JsonSerializerOptions
            {
                WriteIndented = true,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
            };

            _scoreData = new ScoreData();

            // Try to load existing scores
            LoadScores();
        }

        // ---- Properties ----

        /// <summary>
        /// Gets the current score data.
        /// </summary>
        public ScoreData Data => _scoreData;

        /// <summary>
        /// Gets the file path where scores are stored.
        /// </summary>
        public string FilePath => _defaultFilePath;

        // ---- ISaveable Implementation ----

        /// <summary>
        /// Saves score data to a JSON file.
        /// </summary>
        /// <param name="data">The score data to save.</param>
        /// <param name="filePath">The file path to save to.</param>
        public void Save(ScoreData data, string filePath)
        {
            try
            {
                data.LastUpdated = DateTime.Now;
                string json = JsonSerializer.Serialize(data, _jsonOptions);
                File.WriteAllText(filePath, json);
            }
            catch (UnauthorizedAccessException ex)
            {
                throw new InvalidOperationException(
                    "Cannot save scores: Access denied. " + ex.Message, ex);
            }
            catch (IOException ex)
            {
                throw new InvalidOperationException(
                    "Cannot save scores: File I/O error. " + ex.Message, ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(
                    "Cannot save scores: Unexpected error. " + ex.Message, ex);
            }
        }

        /// <summary>
        /// Loads score data from a JSON file.
        /// </summary>
        /// <param name="filePath">The file path to load from.</param>
        /// <returns>The loaded ScoreData, or a new instance if file doesn't exist.</returns>
        public ScoreData? Load(string filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                    return new ScoreData();

                string json = File.ReadAllText(filePath);

                if (string.IsNullOrWhiteSpace(json))
                    return new ScoreData();

                return JsonSerializer.Deserialize<ScoreData>(json, _jsonOptions)
                    ?? new ScoreData();
            }
            catch (JsonException ex)
            {
                System.Diagnostics.Debug.WriteLine($"JSON parse error: {ex.Message}");
                return new ScoreData();
            }
            catch (IOException ex)
            {
                System.Diagnostics.Debug.WriteLine($"File read error: {ex.Message}");
                return new ScoreData();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Unexpected load error: {ex.Message}");
                return new ScoreData();
            }
        }

        // ---- Score Management Methods ----

        /// <summary>
        /// Saves the current score data to the default file.
        /// </summary>
        public void SaveScores()
        {
            Save(_scoreData, _defaultFilePath);
        }

        /// <summary>
        /// Loads score data from the default file.
        /// </summary>
        public void LoadScores()
        {
            _scoreData = Load(_defaultFilePath) ?? new ScoreData();
        }

        /// <summary>
        /// Updates or adds a player's score record.
        /// </summary>
        /// <param name="player">The player whose score to update.</param>
        public void UpdatePlayerScore(Player player)
        {
            try
            {
                // Use LINQ to find existing record
                var existingRecord = _scoreData.Scores
                    .FirstOrDefault(s => s.PlayerName.Equals(player.Name,
                        StringComparison.OrdinalIgnoreCase));

                if (existingRecord != null)
                {
                    // Update existing record
                    existingRecord.Wins = player.Wins;
                    existingRecord.Losses = player.Losses;
                    existingRecord.Draws = player.Draws;
                    existingRecord.LastPlayed = DateTime.Now;
                }
                else
                {
                    // Add new record
                    _scoreData.Scores.Add(new ScoreRecord(player));
                }

                SaveScores();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error updating score: {ex.Message}");
            }
        }

        /// <summary>
        /// Gets the top players sorted by wins using LINQ.
        /// </summary>
        /// <param name="count">Number of top players to return.</param>
        /// <returns>List of top score records.</returns>
        public List<ScoreRecord> GetTopPlayers(int count = 10)
        {
            // Demonstrates LINQ: OrderByDescending, ThenByDescending, Take
            return _scoreData.Scores
                .OrderByDescending(s => s.Wins)
                .ThenByDescending(s => s.WinRate)
                .ThenBy(s => s.Losses)
                .Take(count)
                .ToList();
        }

        /// <summary>
        /// Gets a player's score record by name using LINQ.
        /// </summary>
        /// <param name="playerName">The player's name.</param>
        /// <returns>The score record, or null if not found.</returns>
        public ScoreRecord? GetPlayerScore(string playerName)
        {
            // Demonstrates LINQ: FirstOrDefault with predicate
            return _scoreData.Scores
                .FirstOrDefault(s => s.PlayerName.Equals(playerName,
                    StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Gets total statistics across all players using LINQ.
        /// </summary>
        /// <returns>Dictionary of statistic names and values.</returns>
        public Dictionary<string, int> GetOverallStats()
        {
            // Demonstrates LINQ: Sum, Count and Dictionary<string, int>
            return new Dictionary<string, int>
            {
                ["TotalPlayers"] = _scoreData.Scores.Count,
                ["TotalGames"] = _scoreData.Scores.Sum(s => s.TotalGames),
                ["TotalWins"] = _scoreData.Scores.Sum(s => s.Wins),
                ["TotalDraws"] = _scoreData.Scores.Sum(s => s.Draws)
            };
        }

        /// <summary>
        /// Clears all score records.
        /// </summary>
        public void ClearAllScores()
        {
            _scoreData.Scores.Clear();
            SaveScores();
        }
    }
}
