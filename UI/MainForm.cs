// ============================================================================
// MainForm.cs - Main game window UI (Retro Terminal / CRT Aesthetic)
// Demonstrates: Event-Driven Programming, UI/UX Design, Exception Handling,
//               Separation of Concerns (UI Layer)
// ============================================================================

using System.Drawing.Drawing2D;
using System.Drawing.Text;
using TicTacToe.Core;
using TicTacToe.Data;
using TicTacToe.Entities;

namespace TicTacToe.UI
{
    /// <summary>
    /// Main game form with retro terminal/CRT aesthetic.
    /// </summary>
    public class MainForm : Form
    {
        // ---- Game components ----
        private GameEngine _engine;
        private ScoreManager _scoreManager;

        // ---- UI Controls ----
        private Button[] _boardButtons = new Button[9];

        // Top area
        private Label _titleLabel = null!;
        private Label _subtitleLabel = null!;
        private Label _statusLabel = null!;
        private Label _roundLabel = null!;

        // Score panel
        private Label _player1ScoreLabel = null!;
        private Label _player2ScoreLabel = null!;
        private Label _drawScoreLabel = null!;
        private Label _separatorLabel = null!;

        // Timer
        private Label _timerLabel = null!;
        private System.Windows.Forms.Timer _gameTimer = null!;
        private int _elapsedSeconds;

        // Cursor blink timer
        private System.Windows.Forms.Timer _blinkTimer = null!;
        private bool _cursorVisible = true;

        // Setup panel
        private Panel _setupPanel = null!;
        private TextBox _player1NameBox = null!;
        private TextBox _player2NameBox = null!;
        private ComboBox _gameModeCombo = null!;
        private ComboBox _difficultyCombo = null!;
        private Button _startButton = null!;
        private Label _player2NameLabel = null!;

        // Game control buttons
        private Button _newRoundButton = null!;
        private Button _restartButton = null!;
        private Button _backToMenuButton = null!;

        // Panels
        private Panel _boardPanel = null!;
        private Panel _gameInfoPanel = null!;

        // Scanline effect is painted directly via Form.Paint

        // ---- Terminal color scheme ----
        private readonly Color _bgColor = Color.FromArgb(5, 5, 5);
        private readonly Color _termGreen = Color.FromArgb(0, 255, 65);
        private readonly Color _termGreenDim = Color.FromArgb(0, 170, 45);
        private readonly Color _termGreenDark = Color.FromArgb(0, 80, 20);
        private readonly Color _termGreenFaint = Color.FromArgb(0, 40, 10);
        private readonly Color _termAmber = Color.FromArgb(255, 200, 50);
        private readonly Color _termRed = Color.FromArgb(255, 70, 70);
        private readonly Color _termCyan = Color.FromArgb(50, 255, 220);
        private readonly Color _cellBg = Color.FromArgb(10, 10, 10);
        private readonly Color _cellBorder = Color.FromArgb(0, 120, 30);
        private readonly Color _cellHover = Color.FromArgb(0, 40, 10);
        private readonly Color _winHighlight = Color.FromArgb(255, 176, 0);
        private readonly Color _inputBg = Color.FromArgb(8, 8, 8);

        // ---- Font ----
        private Font _termFont = null!;
        private Font _termFontSmall = null!;
        private Font _termFontLarge = null!;
        private Font _termFontTitle = null!;
        private Font _termFontBoard = null!;

        // ---- Winning line tracking ----
        private int[]? _winningLine = null;

        // ---- Constructor ----

        public MainForm()
        {
            _engine = new GameEngine();
            _scoreManager = new ScoreManager();

            InitializeFonts();
            InitializeUI();
            WireUpEvents();
            ShowSetupPanel();
        }

        // ====================================================================
        // FONT INITIALIZATION
        // ====================================================================

        private void InitializeFonts()
        {
            // Use Consolas (monospace) for terminal look
            string fontFamily = "Consolas";

            // Fallback to Courier New if Consolas not available
            using (var testFont = new Font(fontFamily, 10))
            {
                if (testFont.Name != fontFamily)
                    fontFamily = "Courier New";
            }

            _termFont = new Font(fontFamily, 11F, FontStyle.Regular);
            _termFontSmall = new Font(fontFamily, 9F, FontStyle.Regular);
            _termFontLarge = new Font(fontFamily, 13F, FontStyle.Bold);
            _termFontTitle = new Font(fontFamily, 11F, FontStyle.Bold);
            _termFontBoard = new Font(fontFamily, 36F, FontStyle.Bold);
        }

        // ====================================================================
        // UI INITIALIZATION
        // ====================================================================

        private void InitializeUI()
        {
            // ---- Form settings ----
            this.Text = "TIC-TAC-TOE [TERMINAL v2.0]";
            this.Size = new Size(680, 780);
            this.MinimumSize = new Size(680, 780);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = _bgColor;
            this.ForeColor = _termGreen;
            this.Font = _termFont;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.DoubleBuffered = true;

            // ---- ASCII Art Title ----
            _titleLabel = new Label
            {
                Text = @"  _____ _  _____ _____ _   ___   _____ ___  ___" + "\n" +
                       @" |_   _| |/ ____|_   _/_\\ / __| |_   _/ _ \\| __|" + "\n" +
                       @"   | | | | |      | |/ _ \\ (__    | || (_) | _| " + "\n" +
                       @"   |_| |_|\\____|  |_/_/ \\_\\___|   |_| \\___/|___|",
                Font = new Font("Consolas", 9.5F, FontStyle.Bold),
                ForeColor = _termGreen,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 75,
                Padding = new Padding(0, 5, 0, 0)
            };
            this.Controls.Add(_titleLabel);

            _subtitleLabel = new Label
            {
                Text = "[ SYSTEM READY ] ── v2.0 ── OOP C# Terminal Edition",
                Font = _termFontSmall,
                ForeColor = _termGreenDim,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 22
            };
            this.Controls.Add(_subtitleLabel);

            // ---- Setup panel ----
            CreateSetupPanel();

            // ---- Game info panel ----
            CreateGameInfoPanel();

            // ---- Board panel ----
            CreateBoardPanel();

            // ---- Scanline overlay effect ----
            CreateScanlineOverlay();

            // ---- Timers ----
            _gameTimer = new System.Windows.Forms.Timer { Interval = 1000 };
            _gameTimer.Tick += GameTimer_Tick;

            _blinkTimer = new System.Windows.Forms.Timer { Interval = 530 };
            _blinkTimer.Tick += BlinkTimer_Tick;
            _blinkTimer.Start();
        }

        /// <summary>
        /// Creates a semi-transparent scanline overlay for CRT effect.
        /// </summary>
        private void CreateScanlineOverlay()
        {
            // We'll paint scanlines directly on the form
            this.Paint += MainForm_Paint;
        }

        /// <summary>
        /// Paints CRT scanline effect over the entire form.
        /// </summary>
        private void MainForm_Paint(object? sender, PaintEventArgs e)
        {
            // Draw subtle horizontal scanlines
            using (var pen = new Pen(Color.FromArgb(15, 0, 0, 0), 1))
            {
                for (int y = 0; y < this.ClientSize.Height; y += 3)
                {
                    e.Graphics.DrawLine(pen, 0, y, this.ClientSize.Width, y);
                }
            }

            // Draw a subtle green vignette border
            using (var pen = new Pen(Color.FromArgb(30, 0, 255, 65), 2))
            {
                e.Graphics.DrawRectangle(pen, 1, 1,
                    this.ClientSize.Width - 3, this.ClientSize.Height - 3);
            }
        }

        private void CreateSetupPanel()
        {
            _setupPanel = new Panel
            {
                Size = new Size(530, 400),
                BackColor = _bgColor,
                Padding = new Padding(20)
            };
            this.Controls.Add(_setupPanel);

            int y = 10;
            int labelWidth = 200;
            int inputWidth = 280;
            int rowHeight = 42;

            // Header
            var headerLine = new Label
            {
                Text = "╔══════════════════════════════════════════════╗",
                Font = _termFont,
                ForeColor = _termGreenDim,
                Location = new Point(10, y),
                Size = new Size(510, 22),
                TextAlign = ContentAlignment.MiddleCenter
            };
            _setupPanel.Controls.Add(headerLine);
            y += 22;

            var headerText = new Label
            {
                Text = "║        >> GAME CONFIGURATION <<             ║",
                Font = _termFontTitle,
                ForeColor = _termGreen,
                Location = new Point(10, y),
                Size = new Size(510, 22),
                TextAlign = ContentAlignment.MiddleCenter
            };
            _setupPanel.Controls.Add(headerText);
            y += 22;

            var headerBottom = new Label
            {
                Text = "╚══════════════════════════════════════════════╝",
                Font = _termFont,
                ForeColor = _termGreenDim,
                Location = new Point(10, y),
                Size = new Size(510, 22),
                TextAlign = ContentAlignment.MiddleCenter
            };
            _setupPanel.Controls.Add(headerBottom);
            y += 35;

            // Game Mode
            var modeLabel = new Label
            {
                Text = "> SELECT MODE:",
                Font = _termFont,
                ForeColor = _termGreen,
                Location = new Point(20, y + 3),
                Size = new Size(labelWidth, 22)
            };
            _setupPanel.Controls.Add(modeLabel);

            _gameModeCombo = CreateTerminalCombo(new Point(labelWidth + 25, y), inputWidth);
            _gameModeCombo.Items.AddRange(new object[] { "[1] PLAYER vs PLAYER", "[2] PLAYER vs CPU" });
            _gameModeCombo.SelectedIndex = 0;
            _gameModeCombo.SelectedIndexChanged += GameModeCombo_Changed;
            _setupPanel.Controls.Add(_gameModeCombo);
            y += rowHeight;

            // Difficulty
            var diffLabel = new Label
            {
                Text = "> DIFFICULTY:",
                Font = _termFont,
                ForeColor = _termGreenDark,
                Location = new Point(20, y + 3),
                Size = new Size(labelWidth, 22)
            };
            _setupPanel.Controls.Add(diffLabel);

            _difficultyCombo = CreateTerminalCombo(new Point(labelWidth + 25, y), inputWidth);
            _difficultyCombo.Items.AddRange(new object[] {
                "[E] EASY   - Random", "[M] MEDIUM - Mixed", "[H] HARD   - Minimax" });
            _difficultyCombo.SelectedIndex = 1;
            _difficultyCombo.Enabled = false;
            _setupPanel.Controls.Add(_difficultyCombo);
            y += rowHeight;

            // Player 1
            var p1Label = new Label
            {
                Text = "> PLAYER_1 [X]:",
                Font = _termFont,
                ForeColor = _termAmber,
                Location = new Point(20, y + 3),
                Size = new Size(labelWidth, 22)
            };
            _setupPanel.Controls.Add(p1Label);

            _player1NameBox = CreateTerminalTextBox(new Point(labelWidth + 25, y), inputWidth, "Player_1");
            _setupPanel.Controls.Add(_player1NameBox);
            y += rowHeight;

            // Player 2
            _player2NameLabel = new Label
            {
                Text = "> PLAYER_2 [O]:",
                Font = _termFont,
                ForeColor = _termCyan,
                Location = new Point(20, y + 3),
                Size = new Size(labelWidth, 22)
            };
            _setupPanel.Controls.Add(_player2NameLabel);

            _player2NameBox = CreateTerminalTextBox(new Point(labelWidth + 25, y), inputWidth, "Player_2");
            _setupPanel.Controls.Add(_player2NameBox);
            y += rowHeight + 15;

            // Separator
            var sep = new Label
            {
                Text = "─────────────────────────────────────────────────",
                Font = _termFontSmall,
                ForeColor = _termGreenDark,
                Location = new Point(10, y),
                Size = new Size(510, 18),
                TextAlign = ContentAlignment.MiddleCenter
            };
            _setupPanel.Controls.Add(sep);
            y += 25;

            // Start Button
            _startButton = new Button
            {
                Text = "[ EXECUTE GAME.EXE ]",
                Font = _termFontLarge,
                Size = new Size(490, 50),
                Location = new Point(20, y),
                BackColor = _bgColor,
                ForeColor = _termGreen,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                TextAlign = ContentAlignment.MiddleCenter
            };
            _startButton.FlatAppearance.BorderColor = _termGreen;
            _startButton.FlatAppearance.BorderSize = 2;
            _startButton.FlatAppearance.MouseOverBackColor = _termGreenFaint;
            _startButton.Click += StartButton_Click;
            _startButton.MouseEnter += (s, e) => _startButton.ForeColor = _termAmber;
            _startButton.MouseLeave += (s, e) => _startButton.ForeColor = _termGreen;
            _setupPanel.Controls.Add(_startButton);
        }

        private void CreateGameInfoPanel()
        {
            _gameInfoPanel = new Panel
            {
                Size = new Size(600, 95),
                BackColor = _bgColor,
                Visible = false
            };
            this.Controls.Add(_gameInfoPanel);

            // Top border
            var topBorder = new Label
            {
                Text = "┌──────────────────────────────────────────────────────────────┐",
                Font = _termFontSmall,
                ForeColor = _termGreenDark,
                Location = new Point(0, 0),
                Size = new Size(600, 16),
                TextAlign = ContentAlignment.MiddleCenter
            };
            _gameInfoPanel.Controls.Add(topBorder);

            // Player 1 score
            _player1ScoreLabel = new Label
            {
                Text = "X │ Player_1 ─── W:0 L:0",
                Font = _termFont,
                ForeColor = _termAmber,
                Location = new Point(10, 20),
                Size = new Size(280, 20),
                TextAlign = ContentAlignment.MiddleLeft
            };
            _gameInfoPanel.Controls.Add(_player1ScoreLabel);

            // Draw score center
            _drawScoreLabel = new Label
            {
                Text = "DRAW:0",
                Font = _termFontSmall,
                ForeColor = _termGreenDim,
                Location = new Point(240, 20),
                Size = new Size(120, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };
            _gameInfoPanel.Controls.Add(_drawScoreLabel);

            // Player 2 score
            _player2ScoreLabel = new Label
            {
                Text = "O │ Player_2 ─── W:0 L:0",
                Font = _termFont,
                ForeColor = _termCyan,
                Location = new Point(310, 20),
                Size = new Size(280, 20),
                TextAlign = ContentAlignment.MiddleRight
            };
            _gameInfoPanel.Controls.Add(_player2ScoreLabel);

            // Separator
            _separatorLabel = new Label
            {
                Text = "├──────────────────────────────────────────────────────────────┤",
                Font = _termFontSmall,
                ForeColor = _termGreenDark,
                Location = new Point(0, 42),
                Size = new Size(600, 16),
                TextAlign = ContentAlignment.MiddleCenter
            };
            _gameInfoPanel.Controls.Add(_separatorLabel);

            // Status label
            _statusLabel = new Label
            {
                Text = "> Awaiting input from Player_1 [X]...",
                Font = _termFont,
                ForeColor = _termGreen,
                Location = new Point(10, 60),
                Size = new Size(340, 22),
                TextAlign = ContentAlignment.MiddleLeft
            };
            _gameInfoPanel.Controls.Add(_statusLabel);

            // Round
            _roundLabel = new Label
            {
                Text = "RND:01",
                Font = _termFont,
                ForeColor = _termGreenDim,
                Location = new Point(380, 60),
                Size = new Size(80, 22),
                TextAlign = ContentAlignment.MiddleCenter
            };
            _gameInfoPanel.Controls.Add(_roundLabel);

            // Timer
            _timerLabel = new Label
            {
                Text = "[00:00]",
                Font = _termFontTitle,
                ForeColor = _termGreenDim,
                Location = new Point(470, 60),
                Size = new Size(120, 22),
                TextAlign = ContentAlignment.MiddleRight
            };
            _gameInfoPanel.Controls.Add(_timerLabel);

            // Bottom border
            var bottomBorder = new Label
            {
                Text = "└──────────────────────────────────────────────────────────────┘",
                Font = _termFontSmall,
                ForeColor = _termGreenDark,
                Location = new Point(0, 80),
                Size = new Size(600, 16),
                TextAlign = ContentAlignment.MiddleCenter
            };
            _gameInfoPanel.Controls.Add(bottomBorder);
        }

        private void CreateBoardPanel()
        {
            _boardPanel = new Panel
            {
                Size = new Size(420, 490),
                BackColor = _bgColor,
                Visible = false
            };
            this.Controls.Add(_boardPanel);

            int cellSize = 120;
            int gap = 6;
            int offsetX = 25;
            int offsetY = 5;

            // Board frame top
            var boardTop = new Label
            {
                Text = "┌─────┬─────┬─────┐",
                Font = new Font("Consolas", 14F),
                ForeColor = _termGreenDark,
                Location = new Point(offsetX + 5, offsetY - 2),
                Size = new Size(370, 22),
                TextAlign = ContentAlignment.MiddleCenter
            };
            _boardPanel.Controls.Add(boardTop);

            for (int i = 0; i < 9; i++)
            {
                int row = i / 3;
                int col = i % 3;

                var btn = new Button
                {
                    Size = new Size(cellSize, cellSize),
                    Location = new Point(offsetX + col * (cellSize + gap),
                                        offsetY + 18 + row * (cellSize + gap)),
                    Font = _termFontBoard,
                    BackColor = _cellBg,
                    ForeColor = _termGreen,
                    FlatStyle = FlatStyle.Flat,
                    Text = "",
                    Tag = i,
                    Cursor = Cursors.Hand,
                    TabStop = false
                };
                btn.FlatAppearance.BorderColor = _cellBorder;
                btn.FlatAppearance.BorderSize = 1;
                btn.FlatAppearance.MouseOverBackColor = _cellHover;
                btn.Click += BoardButton_Click;
                btn.MouseEnter += BoardButton_MouseEnter;
                btn.MouseLeave += BoardButton_MouseLeave;

                _boardButtons[i] = btn;
                _boardPanel.Controls.Add(btn);

                // Row separators
                if (col == 2 && row < 2)
                {
                    var rowSep = new Label
                    {
                        Text = "├─────┼─────┼─────┤",
                        Font = new Font("Consolas", 14F),
                        ForeColor = _termGreenDark,
                        Location = new Point(offsetX + 5,
                            offsetY + 18 + (row + 1) * (cellSize + gap) - 5),
                        Size = new Size(370, 12),
                        TextAlign = ContentAlignment.MiddleCenter
                    };
                    _boardPanel.Controls.Add(rowSep);
                }
            }

            // Board frame bottom
            var boardBottom = new Label
            {
                Text = "└─────┴─────┴─────┘",
                Font = new Font("Consolas", 14F),
                ForeColor = _termGreenDark,
                Location = new Point(offsetX + 5,
                    offsetY + 18 + 3 * (cellSize + gap) - 3),
                Size = new Size(370, 22),
                TextAlign = ContentAlignment.MiddleCenter
            };
            _boardPanel.Controls.Add(boardBottom);

            // Control buttons below board
            int btnY = offsetY + 18 + 3 * (cellSize + gap) + 22;
            int btnWidth = 115;
            int btnHeight = 35;

            _newRoundButton = CreateTerminalButton("[NEW RND]", new Point(offsetX, btnY),
                new Size(btnWidth, btnHeight), _termGreen);
            _newRoundButton.Click += NewRoundButton_Click;
            _newRoundButton.Visible = false;
            _boardPanel.Controls.Add(_newRoundButton);

            _restartButton = CreateTerminalButton("[RESTART]", new Point(offsetX + btnWidth + 12, btnY),
                new Size(btnWidth, btnHeight), _termRed);
            _restartButton.Click += RestartButton_Click;
            _restartButton.Visible = false;
            _boardPanel.Controls.Add(_restartButton);

            _backToMenuButton = CreateTerminalButton("[EXIT >>]", new Point(offsetX + 2 * (btnWidth + 12), btnY),
                new Size(btnWidth, btnHeight), _termGreenDim);
            _backToMenuButton.Click += BackToMenuButton_Click;
            _backToMenuButton.Visible = false;
            _boardPanel.Controls.Add(_backToMenuButton);
        }

        // ====================================================================
        // HELPER: Create terminal-styled controls
        // ====================================================================

        private ComboBox CreateTerminalCombo(Point location, int width)
        {
            var combo = new ComboBox
            {
                Location = location,
                Size = new Size(width, 28),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = _termFont,
                BackColor = _inputBg,
                ForeColor = _termGreen
            };
            return combo;
        }

        private TextBox CreateTerminalTextBox(Point location, int width, string defaultText)
        {
            var textBox = new TextBox
            {
                Location = location,
                Size = new Size(width, 28),
                Font = _termFont,
                BackColor = _inputBg,
                ForeColor = _termGreen,
                BorderStyle = BorderStyle.FixedSingle,
                Text = defaultText,
                MaxLength = 20
            };
            textBox.GotFocus += (s, e) =>
            {
                if (textBox.Text == defaultText) textBox.Text = "";
            };
            textBox.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(textBox.Text)) textBox.Text = defaultText;
            };
            return textBox;
        }

        private Button CreateTerminalButton(string text, Point location, Size size, Color borderColor)
        {
            var btn = new Button
            {
                Text = text,
                Font = _termFontSmall,
                Size = size,
                Location = location,
                BackColor = _bgColor,
                ForeColor = borderColor,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderColor = borderColor;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(20, borderColor.R, borderColor.G, borderColor.B);
            btn.MouseEnter += (s, e) => btn.ForeColor = _termAmber;
            btn.MouseLeave += (s, e) => btn.ForeColor = borderColor;
            return btn;
        }

        // ====================================================================
        // EVENT WIRING
        // ====================================================================

        private void WireUpEvents()
        {
            _engine.GameStateChanged += Engine_GameStateChanged;
            _engine.MoveMade += Engine_MoveMade;
            _engine.TurnChanged += Engine_TurnChanged;
        }

        // ====================================================================
        // LAYOUT
        // ====================================================================

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            CenterControls();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            CenterControls();
        }

        private void CenterControls()
        {
            int centerX = this.ClientSize.Width / 2;

            if (_setupPanel != null)
            {
                _setupPanel.Location = new Point(
                    centerX - _setupPanel.Width / 2,
                    _subtitleLabel.Bottom + 20);
            }

            if (_gameInfoPanel != null)
            {
                _gameInfoPanel.Location = new Point(
                    centerX - _gameInfoPanel.Width / 2,
                    _subtitleLabel.Bottom + 10);
            }

            if (_boardPanel != null)
            {
                _boardPanel.Location = new Point(
                    centerX - _boardPanel.Width / 2,
                    (_gameInfoPanel?.Visible == true ? _gameInfoPanel.Bottom : _subtitleLabel.Bottom) + 5);
            }
        }

        // ====================================================================
        // UI STATE MANAGEMENT
        // ====================================================================

        private void ShowSetupPanel()
        {
            _setupPanel.Visible = true;
            _gameInfoPanel.Visible = false;
            _boardPanel.Visible = false;
            _gameTimer.Stop();
            _subtitleLabel.Text = "[ SYSTEM READY ] ── v2.0 ── OOP C# Terminal Edition";
            _subtitleLabel.ForeColor = _termGreenDim;
            CenterControls();
        }

        private void ShowGamePanel()
        {
            _setupPanel.Visible = false;
            _gameInfoPanel.Visible = true;
            _boardPanel.Visible = true;
            _newRoundButton.Visible = true;
            _restartButton.Visible = true;
            _backToMenuButton.Visible = true;
            _subtitleLabel.Text = "[ GAME ACTIVE ] ── SESSION IN PROGRESS";
            _subtitleLabel.ForeColor = _termGreen;
            CenterControls();
        }

        private void UpdateScoreDisplay()
        {
            _player1ScoreLabel.Text =
                $"X │ {_engine.Player1.Name} ─── W:{_engine.Player1.Wins} L:{_engine.Player1.Losses}";
            _player2ScoreLabel.Text =
                $"O │ {_engine.Player2.Name} ─── W:{_engine.Player2.Wins} L:{_engine.Player2.Losses}";
            _drawScoreLabel.Text = $"DRAW:{_engine.Player1.Draws}";
            _roundLabel.Text = $"RND:{_engine.RoundNumber:D2}";
        }

        private void ResetBoardUI()
        {
            _winningLine = null;
            for (int i = 0; i < 9; i++)
            {
                _boardButtons[i].Text = "";
                _boardButtons[i].BackColor = _cellBg;
                _boardButtons[i].ForeColor = _termGreen;
                _boardButtons[i].FlatAppearance.BorderColor = _cellBorder;
                _boardButtons[i].Enabled = true;
                _boardButtons[i].Cursor = Cursors.Hand;
                _boardButtons[i].FlatAppearance.MouseOverBackColor = _cellHover;
            }
        }

        private void HighlightWinningLine(int[]? winLine)
        {
            if (winLine == null) return;
            _winningLine = winLine;
            foreach (int idx in winLine)
            {
                _boardButtons[idx].BackColor = Color.FromArgb(30, 25, 0);
                _boardButtons[idx].ForeColor = _winHighlight;
                _boardButtons[idx].FlatAppearance.BorderColor = _winHighlight;
            }
        }

        private void DisableBoardButtons()
        {
            // Don't use Enabled=false (grays out text). 
            // Instead, set cursor and remove hover. Clicks are ignored by the engine.
            foreach (var btn in _boardButtons)
            {
                btn.Cursor = Cursors.Default;
                btn.FlatAppearance.MouseOverBackColor = _cellBg;
            }
        }

        // ====================================================================
        // EVENT HANDLERS - UI Controls
        // ====================================================================

        private void GameModeCombo_Changed(object? sender, EventArgs e)
        {
            bool isPvC = _gameModeCombo.SelectedIndex == 1;
            _difficultyCombo.Enabled = isPvC;

            if (isPvC)
            {
                _player2NameBox.Text = "CPU_UNIT";
                _player2NameBox.Enabled = false;
                _player2NameLabel.Text = "> CPU_UNIT [O]:";
                _player2NameLabel.ForeColor = _termRed;
            }
            else
            {
                _player2NameBox.Text = "Player_2";
                _player2NameBox.Enabled = true;
                _player2NameLabel.Text = "> PLAYER_2 [O]:";
                _player2NameLabel.ForeColor = _termCyan;
            }
        }

        private void StartButton_Click(object? sender, EventArgs e)
        {
            try
            {
                string p1Name = _player1NameBox.Text.Trim();
                string p2Name = _player2NameBox.Text.Trim();

                if (string.IsNullOrWhiteSpace(p1Name) || p1Name == "Player_1")
                    p1Name = "Player_1";

                if (_gameModeCombo.SelectedIndex == 1)
                {
                    var difficulty = _difficultyCombo.SelectedIndex switch
                    {
                        0 => ComputerPlayer.DifficultyLevel.Easy,
                        1 => ComputerPlayer.DifficultyLevel.Medium,
                        2 => ComputerPlayer.DifficultyLevel.Hard,
                        _ => ComputerPlayer.DifficultyLevel.Medium
                    };
                    _engine.SetupPvC(p1Name, difficulty);
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(p2Name) || p2Name == "Player_2")
                        p2Name = "Player_2";
                    _engine.SetupPvP(p1Name, p2Name);
                }

                LoadSavedScores();
                ResetBoardUI();
                UpdateScoreDisplay();
                ShowGamePanel();

                _elapsedSeconds = 0;
                _timerLabel.Text = "[00:00]";
                _gameTimer.Start();
                _engine.StartGame();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"[ERROR] Failed to initialize: {ex.Message}",
                    "SYSTEM ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BoardButton_Click(object? sender, EventArgs e)
        {
            try
            {
                if (sender is not Button btn) return;
                if (btn.Tag is not int position) return;
                if (_engine.State != GameState.InProgress) return;
                if (!_engine.CurrentPlayer.IsHuman) return;

                if (_engine.MakeMove(position))
                {
                    if (_engine.State == GameState.InProgress && !_engine.CurrentPlayer.IsHuman)
                    {
                        var aiTimer = new System.Windows.Forms.Timer { Interval = 350 };
                        aiTimer.Tick += (s, args) =>
                        {
                            aiTimer.Stop();
                            aiTimer.Dispose();
                            _engine.MakeAIMove();
                        };
                        aiTimer.Start();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"[ERROR] {ex.Message}",
                    "RUNTIME ERROR", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BoardButton_MouseEnter(object? sender, EventArgs e)
        {
            if (sender is Button btn && btn.Tag is int pos)
            {
                // Only show ghost preview on empty cells during active game
                if (_engine.State == GameState.InProgress &&
                    _engine.CurrentPlayer.IsHuman &&
                    _engine.Board.IsCellAvailable(pos))
                {
                    btn.Text = _engine.CurrentPlayer.Marker.ToString();
                    btn.ForeColor = Color.FromArgb(80,
                        _engine.CurrentPlayer.Marker == 'X' ? _termAmber : _termCyan);
                }
            }
        }

        private void BoardButton_MouseLeave(object? sender, EventArgs e)
        {
            if (sender is Button btn && btn.Tag is int pos)
            {
                // Only clear ghost preview on empty cells
                if (_engine.Board.IsCellAvailable(pos))
                {
                    btn.Text = "";
                    btn.ForeColor = _termGreen;
                }
            }
        }

        private void NewRoundButton_Click(object? sender, EventArgs e)
        {
            try
            {
                ResetBoardUI();
                _elapsedSeconds = 0;
                _timerLabel.Text = "[00:00]";
                _gameTimer.Start();
                _engine.NewRound();
                UpdateScoreDisplay();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"[ERROR] {ex.Message}",
                    "SYSTEM ERROR", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void RestartButton_Click(object? sender, EventArgs e)
        {
            try
            {
                var result = MessageBox.Show(
                    "[WARNING] All session data will be lost.\nProceed with system reset?",
                    "CONFIRM RESET",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    _engine.Reset();
                    ResetBoardUI();
                    UpdateScoreDisplay();
                    _elapsedSeconds = 0;
                    _timerLabel.Text = "[00:00]";
                    _gameTimer.Start();
                    _engine.StartGame();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"[ERROR] {ex.Message}",
                    "SYSTEM ERROR", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BackToMenuButton_Click(object? sender, EventArgs e)
        {
            try
            {
                SaveCurrentScores();
                _engine.Reset();
                _gameTimer.Stop();
                ShowSetupPanel();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"[ERROR] {ex.Message}",
                    "SYSTEM ERROR", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void GameTimer_Tick(object? sender, EventArgs e)
        {
            if (_engine.State == GameState.InProgress)
            {
                _elapsedSeconds++;
                int minutes = _elapsedSeconds / 60;
                int seconds = _elapsedSeconds % 60;
                _timerLabel.Text = $"[{minutes:D2}:{seconds:D2}]";
            }
        }

        /// <summary>
        /// Blink timer - creates the classic terminal cursor blink effect on the status label.
        /// </summary>
        private void BlinkTimer_Tick(object? sender, EventArgs e)
        {
            _cursorVisible = !_cursorVisible;

            if (_engine.State == GameState.InProgress && _statusLabel != null)
            {
                string text = _statusLabel.Text;
                if (_cursorVisible)
                {
                    if (!text.EndsWith("_"))
                        _statusLabel.Text = text + "_";
                }
                else
                {
                    if (text.EndsWith("_"))
                        _statusLabel.Text = text.TrimEnd('_');
                }
            }
        }

        // ====================================================================
        // EVENT HANDLERS - Game Engine Events
        // ====================================================================

        private void Engine_GameStateChanged(object? sender, GameStateChangedEventArgs e)
        {
            try
            {
                switch (e.NewState)
                {
                    case GameState.InProgress:
                        _statusLabel.Text = $"> {_engine.CurrentPlayer.Name}'s turn [{_engine.CurrentPlayer.Marker}]";
                        _statusLabel.ForeColor = _engine.CurrentPlayer.Marker == 'X' ? _termAmber : _termCyan;
                        break;

                    case GameState.WinX:
                    case GameState.WinO:
                        var winner = _engine.GetWinner();
                        _statusLabel.Text = $">> {winner?.Name} WINS! <<  [VICTORY]";
                        _statusLabel.ForeColor = _winHighlight;
                        _gameTimer.Stop();
                        HighlightWinningLine(e.WinningLine);
                        DisableBoardButtons();
                        UpdateScoreDisplay();
                        SaveCurrentScores();
                        break;

                    case GameState.Draw:
                        _statusLabel.Text = ">> DRAW <<  [NO WINNER DETECTED]";
                        _statusLabel.ForeColor = _termGreenDim;
                        _gameTimer.Stop();
                        DisableBoardButtons();
                        UpdateScoreDisplay();
                        SaveCurrentScores();
                        // Dim all cells for draw
                        for (int i = 0; i < 9; i++)
                        {
                            _boardButtons[i].ForeColor = _termGreenDark;
                            _boardButtons[i].FlatAppearance.BorderColor = _termGreenDark;
                        }
                        break;

                    case GameState.NotStarted:
                        _statusLabel.Text = "> Waiting for initialization...";
                        _statusLabel.ForeColor = _termGreenDim;
                        break;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"UI update error: {ex.Message}");
            }
        }

        private void Engine_MoveMade(object? sender, MoveMadeEventArgs e)
        {
            try
            {
                if (e.Position >= 0 && e.Position < 9)
                {
                    _boardButtons[e.Position].Text = e.Marker.ToString();
                    _boardButtons[e.Position].ForeColor = e.Marker == 'X' ? _termAmber : _termCyan;
                    // Don't set Enabled=false — WinForms grays out disabled button text.
                    // The click handler already ignores occupied cells via the engine.
                    _boardButtons[e.Position].FlatAppearance.MouseOverBackColor = _cellBg;
                    _boardButtons[e.Position].Cursor = Cursors.Default;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Move UI error: {ex.Message}");
            }
        }

        private void Engine_TurnChanged(object? sender, Player player)
        {
            try
            {
                _statusLabel.Text = $"> {player.Name}'s turn [{player.Marker}]";
                _statusLabel.ForeColor = player.Marker == 'X' ? _termAmber : _termCyan;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Turn UI error: {ex.Message}");
            }
        }

        // ====================================================================
        // SCORE PERSISTENCE
        // ====================================================================

        private void SaveCurrentScores()
        {
            try
            {
                _scoreManager.UpdatePlayerScore(_engine.Player1);
                if (_engine.Player2.IsHuman)
                    _scoreManager.UpdatePlayerScore(_engine.Player2);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Score save error: {ex.Message}");
            }
        }

        private void LoadSavedScores()
        {
            try
            {
                var p1Score = _scoreManager.GetPlayerScore(_engine.Player1.Name);
                var p2Score = _scoreManager.GetPlayerScore(_engine.Player2.Name);

                if (p1Score != null)
                {
                    _engine.LoadPlayerScores(
                        p1Score.Wins, p1Score.Losses, p1Score.Draws,
                        p2Score?.Wins ?? 0, p2Score?.Losses ?? 0, p2Score?.Draws ?? 0);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Score load error: {ex.Message}");
            }
        }

        // ====================================================================
        // CLEANUP
        // ====================================================================

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            try
            {
                SaveCurrentScores();
                _gameTimer?.Stop();
                _gameTimer?.Dispose();
                _blinkTimer?.Stop();
                _blinkTimer?.Dispose();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Cleanup error: {ex.Message}");
            }
            finally
            {
                base.OnFormClosing(e);
            }
        }
    }
}
