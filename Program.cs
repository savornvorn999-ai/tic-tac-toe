// ============================================================================
// Program.cs - Application entry point
// Tic Tac Toe - Advanced OOP C# Game
// ============================================================================

using TicTacToe.UI;

namespace TicTacToe
{
    /// <summary>
    /// Application entry point. Configures and launches the main game window.
    /// </summary>
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            try
            {
                // Initialize application configuration (High DPI, font, etc.)
                ApplicationConfiguration.Initialize();

                // Launch the main game form
                Application.Run(new MainForm());
            }
            catch (Exception ex)
            {
                // Global exception handler - prevents unhandled crashes
                MessageBox.Show(
                    $"A critical error occurred:\n\n{ex.Message}\n\nThe application will now close.",
                    "Fatal Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
