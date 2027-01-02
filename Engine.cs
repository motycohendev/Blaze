using Blaze.Core;
using Blaze.Core.MoveGen;
using Blaze.Notation;
using Blaze.Search;

namespace Blaze
{
    public static class Engine
    {

        public const int MAX_THINKING_TIME_MS = 1000;

        /// <summary>
        /// The position of the current board, shared across the engine.
        /// </summary>
        public static Position CurrentPosition { get; private set; }

        static Engine()
        {
            CurrentPosition = Fen.Parse(Fen.StartingFenString);
        }

        /// <summary>
        /// Loads a position from a FEN string.
        /// </summary>
        public static void LoadPosition(string fen)
        {
            CurrentPosition = Fen.Parse(fen);
            CurrentPosition.ZobristHistory.Clear();
        }

        /// <summary>
        /// Makes a move on the board and updates all the relevent information
        /// </summary>
        public static void MakeMove(Move move)
        {
            CurrentPosition.MakeMove(move);
        }

        /// <summary>
        /// Unmakes a move on the board and updates all the relevent information
        /// </summary>
        public static void UndoMove(Move move)
        {
            CurrentPosition.UndoMove(move);
        }

        /// <summary>
        /// Returns an array of all legal moves for the current position.
        /// </summary>
        public static int GetLegalMoves(ref Span<Move> moves, bool generateCapturesOnly = false)
        {
            return MoveGenerator.GenerateLegalMoves(CurrentPosition, ref moves, generateCapturesOnly);
        }

        public static Move StartThinking()
        {
            return Searcher.StartNewSearch(CurrentPosition, MAX_THINKING_TIME_MS);
        }

        /// <summary>
        /// Displays the current board and its FEN representation.
        /// </summary>
        public static void DisplayPosition()
        {
            for (int rank = 7; rank >= 0; rank--)
            {
                Console.WriteLine(" +---+---+---+---+---+---+---+---+");
                string line = $" | ";

                for (int file = 0; file < 8; file++)
                {
                    Square square = new(rank * 8 + file);
                    Piece piece = CurrentPosition.board.GetPieceAt(square);

                    char symbol = piece.IsNone ? ' ' : GetPieceSymbol(piece);

                    line += symbol + " | ";
                }

                line += $"{rank + 1}";

                Console.WriteLine(line);
            }
            Console.WriteLine(" +---+---+---+---+---+---+---+---+");
            Console.WriteLine("   a   b   c   d   e   f   g   h");
            Console.WriteLine();

            Console.WriteLine($"Side to move: {CurrentPosition.SideToMove}");
            Console.WriteLine($"FEN: {Fen.Generate(CurrentPosition)}");
        }

        private static char GetPieceSymbol(Piece piece)
        {
            char symbol = piece.Type switch
            {
                PieceType.Pawn => 'p',
                PieceType.Knight => 'n',
                PieceType.Bishop => 'b',
                PieceType.Rook => 'r',
                PieceType.Queen => 'q',
                PieceType.King => 'k',
                _ => '.'
            };

            return piece.Color == Color.White ? char.ToUpperInvariant(symbol) : symbol;
        }
    }
}
