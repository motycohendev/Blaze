using Blaze.Core;

namespace Blaze.Notation
{
    public static class FEN
    {
        public const string StartingFenString = "rnbqkbnr/pppppppp/8/8/8/8/PPPPPPPP/RNBQKBNR w KQkq - 0 1";

        public static Position Parse(string fen)
        {
            if (string.IsNullOrWhiteSpace(fen))
                throw new ArgumentException("FEN string cannot be null or whitespace.", nameof(fen));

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

            foreach (char c in field)
            {
                position.CastlingRights |= c switch
                {
                    'K' => CastlingRights.WhiteKingSide,
                    'Q' => CastlingRights.WhiteQueenSide,
                    'k' => CastlingRights.BlackKingSide,
                    'q' => CastlingRights.BlackQueenSide,
                    _ => throw new FormatException("Invalid FEN castling rights."),
                };
            }
        }

        private static void ParseEnPassant(string field, Position position)
        {
            if (field == "-") {
                position.EnPassantSquare = Square.None;
                return;
            }
            if (!Square.TryParse(field, out Square square))
                throw new FormatException("Invalid FEN en passant square.");

            if (square.Rank != 2 && square.Rank != 5)
                throw new FormatException("Invalid FEN en passant rank.");

            position.EnPassantSquare = square;

        }
    }
}