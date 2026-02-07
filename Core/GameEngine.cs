// ============================================================================
// GameEngine.cs - Main game logic controller
// Demonstrates: Event Handling, Encapsulation, Separation of Concerns,
//               Generic Collections, Exception Handling
// ============================================================================

using TicTacToe.Entities;
using TicTacToe.Interfaces;

namespace TicTacToe.Core
{
    /// <summary>
    /// Custom event arguments for game state changes.
    /// </summary>
    public class GameStateChangedEventArgs : EventArgs
    {
        public GameState NewState { get; }
        public GameState OldState { get; }
        public Player? CurrentPlayer { get; }
        public int? LastMove { get; }
        public int[]? WinningLine { get; }

        public GameStateChangedEventArgs(GameState newState, GameState oldState,
            Player? currentPlayer = null, int? lastMove = null, int[]? winningLine = null)
        {
            NewState = newState;
            OldState = oldState;
            CurrentPlayer = currentPlayer;
            LastMove = lastMove;
            WinningLine = winningLine;
        }
    }

    /// <summary>
    /// Custom event arguments for move events.
    /// </summary>
    public class MoveMadeEventArgs : EventArgs
    {
        public Player Player { get; }
        public int Position { get; }
        public char Marker { get; }

        public MoveMadeEventArgs(Player player, int position, char marker)
        {
            Player = player;
            Position = position;
            Marker = marker;
        }
    }

    /// <summary>
    /// The main game engine that controls game flow, turn management,
    /// and coordinates between players and the board.
    /// </summary>
    public class GameEngine : IResettable
    {
        // ---- Private fields ----
        private GameBoard _board;
        private Player _player1;
        private Player _player2;
        private Player _currentPlayer;
        private GameState _state;
        private GameMode _mode;
        private int _roundNumber;
        private DateTime _gameStartTime;
        private int _moveTimerSeconds;

        // ---- Events (Event Handling) ----

        /// <summary>
        /// Raised when the game state changes.
        /// </summary>
        public event EventHandler<GameStateChangedEventArgs>? GameStateChanged;

        /// <summary>
        /// Raised when a move is made on the board.
        /// </summary>
        public event EventHandler<MoveMadeEventArgs>? MoveMade;

        /// <summary>
        /// Raised when it's a new player's turn.
        /// </summary>
        public event EventHandler<Player>? TurnChanged;

        // ---- Constructor ----

        /// <summary>
        /// Creates a new game engine instance.
        /// </summary>
        public GameEngine()
        {
            _board = new GameBoard();
            _player1 = new HumanPlayer("Player 1", 'X');
            _player2 = new HumanPlayer("Player 2", 'O');
            _currentPlayer = _player1;
            _state = GameState.NotStarted;
            _mode = GameMode.PlayerVsPlayer;
            _roundNumber = 1;
            _moveTimerSeconds = 0;
        }

        // ---- Properties ----

        /// <summary>Gets the game board.</summary>
        public GameBoard Board => _board;

        /// <summary>Gets Player 1.</summary>
        public Player Player1 => _player1;

        /// <summary>Gets Player 2.</summary>
        public Player Player2 => _player2;

        /// <summary>Gets the current player whose turn it is.</summary>
        public Player CurrentPlayer => _currentPlayer;

        /// <summary>Gets the current game state.</summary>
        public GameState State => _state;

        /// <summary>Gets the game mode.</summary>
        public GameMode Mode => _mode;

        /// <summary>Gets the current round number.</summary>
        public int RoundNumber => _roundNumber;

        /// <summary>Gets the elapsed game time.</summary>
        public TimeSpan ElapsedTime => DateTime.Now - _gameStartTime;

        /// <summary>Gets or sets the move timer in seconds.</summary>
        public int MoveTimerSeconds
        {
            get => _moveTimerSeconds;
            set => _moveTimerSeconds = Math.Max(0, value);
        }

        /// <summary>Whether the engine is in default state.</summary>
        public bool IsDefault => _state == GameState.NotStarted && _board.IsDefault;

        // ---- Game Setup Methods ----

        /// <summary>
        /// Configures the game for Player vs Player mode.
        /// </summary>
        /// <param name="player1Name">Name of Player 1 (X).</param>
        /// <param name="player2Name">Name of Player 2 (O).</param>
        public void SetupPvP(string player1Name, string player2Name)
        {
            try
            {
                _mode = GameMode.PlayerVsPlayer;
                _player1 = new HumanPlayer(
                    string.IsNullOrWhiteSpace(player1Name) ? "Player 1" : player1Name, 'X');
                _player2 = new HumanPlayer(
                    string.IsNullOrWhiteSpace(player2Name) ? "Player 2" : player2Name, 'O');
                _currentPlayer = _player1;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to setup PvP game.", ex);
            }
        }

        /// <summary>
        /// Configures the game for Player vs Computer mode.
        /// </summary>
        /// <param name="playerName">Name of the human player.</param>
        /// <param name="difficulty">AI difficulty level.</param>
        public void SetupPvC(string playerName, ComputerPlayer.DifficultyLevel difficulty)
        {
            try
            {
                _mode = GameMode.PlayerVsComputer;
                _player1 = new HumanPlayer(
                    string.IsNullOrWhiteSpace(playerName) ? "Player" : playerName, 'X');
                _player2 = new ComputerPlayer("Computer", 'O', difficulty);
                _currentPlayer = _player1;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to setup PvC game.", ex);
            }
        }

        /// <summary>
        /// Loads existing scores into the players.
        /// </summary>
        public void LoadPlayerScores(int p1Wins, int p1Losses, int p1Draws,
            int p2Wins, int p2Losses, int p2Draws)
        {
            _player1.Wins = p1Wins;
            _player1.Losses = p1Losses;
            _player1.Draws = p1Draws;
            _player2.Wins = p2Wins;
            _player2.Losses = p2Losses;
            _player2.Draws = p2Draws;
        }

        // ---- Game Flow Methods ----

        /// <summary>
        /// Starts a new game round.
        /// </summary>
        public void StartGame()
        {
            _board.Reset();
            _currentPlayer = _player1;
            _gameStartTime = DateTime.Now;

            var oldState = _state;
            _state = GameState.InProgress;

            // Fire events
            GameStateChanged?.Invoke(this,
                new GameStateChangedEventArgs(GameState.InProgress, oldState, _currentPlayer));
            TurnChanged?.Invoke(this, _currentPlayer);
        }

        /// <summary>
        /// Processes a move at the given board position.
        /// </summary>
        /// <param name="position">The cell index (0-8) to play.</param>
        /// <returns>True if the move was valid and processed.</returns>
        public bool MakeMove(int position)
        {
            try
            {
                // Validate game state
                if (_state != GameState.InProgress)
                    return false;

                // Validate and place the move
                if (!_board.PlaceMarker(position, _currentPlayer.Marker))
                    return false;

                // Fire move event
                MoveMade?.Invoke(this,
                    new MoveMadeEventArgs(_currentPlayer, position, _currentPlayer.Marker));

                // Check for win
                if (_board.CheckWin(_currentPlayer.Marker))
                {
                    var oldState = _state;
                    _state = _currentPlayer.Marker == 'X' ? GameState.WinX : GameState.WinO;

                    // Update scores
                    _currentPlayer.RecordWin();
                    GetOpponent().RecordLoss();

                    int[]? winLine = _board.GetWinningLine(_currentPlayer.Marker);
                    GameStateChanged?.Invoke(this,
                        new GameStateChangedEventArgs(_state, oldState, _currentPlayer,
                            position, winLine));
                    return true;
                }

                // Check for draw
                if (_board.IsFull)
                {
                    var oldState = _state;
                    _state = GameState.Draw;

                    // Update scores
                    _player1.RecordDraw();
                    _player2.RecordDraw();

                    GameStateChanged?.Invoke(this,
                        new GameStateChangedEventArgs(GameState.Draw, oldState, _currentPlayer, position));
                    return true;
                }

                // Switch turns
                SwitchTurn();
                return true;
            }
            catch (Exception ex)
            {
                // Exception handling - prevent game crashes
                System.Diagnostics.Debug.WriteLine($"Error in MakeMove: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Processes the AI's move when it's the computer's turn.
        /// </summary>
        /// <returns>The position the AI chose, or -1 if not the AI's turn.</returns>
        public int MakeAIMove()
        {
            try
            {
                if (_state != GameState.InProgress)
                    return -1;

                if (_currentPlayer.IsHuman)
                    return -1;

                char[] boardState = _board.GetBoardState();
                int move = _currentPlayer.GetMove(boardState);

                if (move >= 0 && move < GameBoard.TotalCells)
                {
                    MakeMove(move);
                    return move;
                }

                return -1;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in MakeAIMove: {ex.Message}");
                return -1;
            }
        }

        /// <summary>
        /// Starts a new round, keeping the scores and incrementing the round number.
        /// </summary>
        public void NewRound()
        {
            _roundNumber++;
            StartGame();
        }

        /// <summary>
        /// Fully resets the game engine (scores, rounds, board).
        /// </summary>
        public void Reset()
        {
            _board.Reset();
            _player1.Reset();
            _player2.Reset();
            _currentPlayer = _player1;
            _roundNumber = 1;

            var oldState = _state;
            _state = GameState.NotStarted;

            GameStateChanged?.Invoke(this,
                new GameStateChangedEventArgs(GameState.NotStarted, oldState));
        }

        // ---- Helper Methods ----

        /// <summary>
        /// Gets the opponent of the current player.
        /// </summary>
        private Player GetOpponent()
        {
            return _currentPlayer == _player1 ? _player2 : _player1;
        }

        /// <summary>
        /// Switches the turn to the other player.
        /// </summary>
        private void SwitchTurn()
        {
            _currentPlayer = GetOpponent();
            TurnChanged?.Invoke(this, _currentPlayer);
        }

        /// <summary>
        /// Checks if the game is over (win or draw).
        /// </summary>
        public bool IsGameOver =>
            _state == GameState.WinX ||
            _state == GameState.WinO ||
            _state == GameState.Draw;

        /// <summary>
        /// Gets the winner, or null if no winner yet.
        /// </summary>
        public Player? GetWinner()
        {
            return _state switch
            {
                GameState.WinX => _player1.Marker == 'X' ? _player1 : _player2,
                GameState.WinO => _player1.Marker == 'O' ? _player1 : _player2,
                _ => null
            };
        }
    }
}
