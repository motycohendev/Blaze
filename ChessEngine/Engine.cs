using Blaze.Core;
using Blaze.Notation;

namespace Blaze.ChessEngine
{
    /// <summary>
    /// Manages the chess engine and its current position.
    /// </summary>
    public static class Engine
    {
        public static Position Position;

        static Engine()
        {
            Position = Fen.Parse(Fen.StartingPosition);
        }

        /// <summary>
        /// Loads a new position into the engine.
        /// </summary>
        public static void SetPosition(Position position)
        {
            Position = position;
        }

        /// <summary>
        /// Resets the engine to the starting position.
        /// </summary>
        public static void NewGame()
        {
            Position = Fen.Parse(Fen.StartingPosition);
        }

        /// <summary>
        /// Loads a position from a FEN string.
        /// </summary>
        public static void LoadFen(string fen)
        {
            Position = Fen.Parse(fen);
        }
    }
}