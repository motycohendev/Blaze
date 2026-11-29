using Blaze.ChessEngine;
using Blaze.Core;
using System.Text;

namespace Blaze.Notation
{
    /// <summary>
    /// Parses and generates Forsyth-Edwards Notation (FEN).
    /// </summary>
    public static class Fen
    {
        public const string StartingPosition = "rnbqkbnr/pppppppp/8/8/8/8/PPPPPPPP/RNBQKBNR w KQkq - 0 1";

        /// <summary>
        /// Parses a FEN string into a chess position.
        /// </summary>
        public static Position Parse(string fen)
        {
            if (string.IsNullOrWhiteSpace(fen))
                throw new ArgumentException("FEN cannot be empty.", nameof(fen));

            string[] fields = fen.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            if (fields.Length != 6)
                throw new FormatException("FEN must contain exactly six fields.");

            Position position = new();

            ParsePiecePlacement(fields[0], position);
            ParseSideToMove(fields[1], position);
            ParseCastlingRights(fields[2], position);
            ParseEnPassant(fields[3], position);

            if (!int.TryParse(fields[4], out int halfmoveClock) || halfmoveClock < 0)
                throw new FormatException("Invalid FEN halfmove clock.");

            if (!int.TryParse(fields[5], out int fullmoveNumber) || fullmoveNumber < 1)
                throw new FormatException("Invalid FEN fullmove number.");

            position.HalfmoveClock = halfmoveClock;
            position.FullmoveNumber = fullmoveNumber;

            return position;
        }

        /// <summary>
        /// Converts a chess position into a FEN string.
        /// </summary>
        public static string Generate(Position position)
        {
            StringBuilder fen = new();

            // Piece placement.
            for (int rank = 7; rank >= 0; rank--)
            {
                int emptySquares = 0;

                for (int file = 0; file < 8; file++)
                {
                    Square square = new(rank * 8 + file);
                    Piece piece = position.Board.GetPieceAt(square);

                    if (piece.IsNone)
                    {
                        emptySquares++;
                        continue;
                    }

                    if (emptySquares > 0)
                    {
                        fen.Append(emptySquares);
                        emptySquares = 0;
                    }

                    fen.Append(GetPieceSymbol(piece));
                }

                if (emptySquares > 0)
                    fen.Append(emptySquares);

                if (rank > 0)
                    fen.Append('/');
            }

            // Side to move.
            fen.Append(position.SideToMove == Color.White ? " w " : " b ");

            // Castling rights.
            CastlingRights rights = position.CastlingRights;

            if (rights == CastlingRights.None)
            {
                fen.Append('-');
            }
            else
            {
                if ((rights & CastlingRights.WhiteKingSide) != 0)
                    fen.Append('K');

                if ((rights & CastlingRights.WhiteQueenSide) != 0)
                    fen.Append('Q');

                if ((rights & CastlingRights.BlackKingSide) != 0)
                    fen.Append('k');

                if ((rights & CastlingRights.BlackQueenSide) != 0)
                    fen.Append('q');
            }

            // En passant square.
            fen.Append(' ');

            fen.Append(position.EnPassantSquare == -1 ? "-" : new Square(position.EnPassantSquare).ToString());

            // Move counters.
            fen.Append($" {position.HalfmoveClock}");
            fen.Append($" {position.FullmoveNumber}");

            return fen.ToString();
        }

        /// <summary>
        /// Displays the current board and its FEN representation.
        /// </summary>
        public static void DisplayPosition()
        {
            for (int rank = 7; rank >= 0; rank--)
            {
                Console.WriteLine(" +---+---+---+---+---+---+---+---+");
                string line = "";

                for (int file = 0; file < 8; file++)
                {
                    Square square = new(rank * 8 + file);
                    Piece piece = Engine.Position.Board.GetPieceAt(square);

                    char symbol = piece.IsNone ? '.' : GetPieceSymbol(piece);

                    line += $" | {symbol}";
                }

                Console.WriteLine($"{line} | {rank + 1}");
            }

            Console.WriteLine(" +---+---+---+---+---+---+---+---+");
            Console.WriteLine("   a   b   c   d   e   f   g   h");
            Console.WriteLine();

            Console.WriteLine($"Side to move: {Engine.Position.SideToMove}");
            Console.WriteLine($"FEN: {Fen.Generate(Engine.Position)}");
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

        private static void ParsePiecePlacement(string field, Position position)
        {
            string[] ranks = field.Split('/');

            if (ranks.Length != 8)
                throw new FormatException("FEN must contain exactly eight ranks.");

            for (int rank = 7; rank >= 0; rank--)
            {
                int file = 0;

                foreach (char symbol in ranks[7 - rank])
                {
                    if (symbol >= '1' && symbol <= '8')
                    {
                        file += symbol - '0';
                    }
                    else
                    {
                        if (file >= 8)
                            throw new FormatException("Invalid piece placement.");

                        Piece piece = ParsePiece(symbol);

                        position.Board.AddPiece(piece, new Square(rank * 8 + file));

                        file++;
                    }

                    if (file > 8)
                        throw new FormatException("Invalid rank width.");
                }

                if (file != 8)
                    throw new FormatException("Each rank must contain exactly eight squares.");
            }
        }

        private static Piece ParsePiece(char symbol)
        {
            Color color = char.IsUpper(symbol) ? Color.White : Color.Black;

            PieceType type = char.ToLowerInvariant(symbol) switch
            {
                'p' => PieceType.Pawn,
                'n' => PieceType.Knight,
                'b' => PieceType.Bishop,
                'r' => PieceType.Rook,
                'q' => PieceType.Queen,
                'k' => PieceType.King,

                _ => throw new FormatException($"Invalid FEN piece: {symbol}")
            };

            return new Piece(type, color);
        }

        private static void ParseSideToMove(string field, Position position)
        {
            position.SideToMove = field switch
            {
                "w" => Color.White,
                "b" => Color.Black,

                _ => throw new FormatException("Invalid FEN side to move.")
            };
        }

        private static void ParseCastlingRights(string field, Position position)
        {
            if (field == "-")
            {
                position.CastlingRights = CastlingRights.None;
                return;
            }

            CastlingRights rights = CastlingRights.None;

            foreach (char symbol in field)
            {
                CastlingRights right = symbol switch
                {
                    'K' => CastlingRights.WhiteKingSide,
                    'Q' => CastlingRights.WhiteQueenSide,
                    'k' => CastlingRights.BlackKingSide,
                    'q' => CastlingRights.BlackQueenSide,

                    _ => throw new FormatException("Invalid FEN castling rights.")
                };

                if ((rights & right) != 0)
                    throw new FormatException("Duplicate FEN castling right.");

                rights |= right;
            }

            position.CastlingRights = rights;
        }

        private static void ParseEnPassant(string field, Position position)
        {
            if (field == "-")
            {
                position.EnPassantSquare = -1;
                return;
            }

            if (!Square.TryParse(field, out Square square))
                throw new FormatException("Invalid FEN en passant square.");

            if (square.Rank != 2 && square.Rank != 5)
                throw new FormatException("Invalid FEN en passant rank.");

            position.EnPassantSquare = square.Index;
        }
    }
}