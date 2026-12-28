namespace Blaze.Core.MoveGen
{
    /// <summary>
    /// Represents an internal encoding of a chess move.
    /// </summary>
    public readonly struct Move : IEquatable<Move>
    {
        public Square StartingSquare { get; }
        public Square TargetSquare { get; }
        public PieceType PromotionPiece { get; }

        public Move(Square startingSquare, Square targetSquare, PieceType promotionPiece = PieceType.None)
        {
            StartingSquare = startingSquare;
            TargetSquare = targetSquare;
            PromotionPiece = promotionPiece;
        }

        public bool IsNone => this == None;

        /// <summary>
        /// Represents an empty move.
        /// </summary>
        public static Move None => new(Square.None, Square.None);

        /// <summary>
        /// Parses a move in UCI notation (e.g. e2e4 or e7e8q).
        /// </summary>
        public static Move Parse(string move)
        {
            if (move == null || (move.Length != 4 && move.Length != 5))
                throw new FormatException("Invalid UCI move format.");

            if (!Square.TryParse(move.Substring(0, 2), out Square startingSquare))
                throw new FormatException("Invalid starting square.");

            if (!Square.TryParse(move.Substring(2, 2), out Square targetSquare))
                throw new FormatException("Invalid target square.");

            PieceType promotionPiece = PieceType.None;

            if (move.Length == 5)
            {
                promotionPiece = char.ToLowerInvariant(move[4]) switch
                {
                    'q' => PieceType.Queen,
                    'r' => PieceType.Rook,
                    'b' => PieceType.Bishop,
                    'n' => PieceType.Knight,
                    _ => throw new FormatException("Invalid promotion piece.")
                };
            }

            return new Move(startingSquare, targetSquare, promotionPiece);
        }

        /// <summary>
        /// Returns the move in UCI notation.
        /// </summary>
        public override string ToString()
        {
            string move = StartingSquare.ToString() + TargetSquare.ToString();

            return PromotionPiece == PieceType.None ? move : move + PromotionPiece switch
                {
                    PieceType.Queen => "q",
                    PieceType.Rook => "r",
                    PieceType.Bishop => "b",
                    PieceType.Knight => "n",
                    _ => string.Empty
                };
        }

        /// <summary>
        /// Determines whether this move is equal to another move.
        /// </summary>
        public bool Equals(Move other)
        {
            return StartingSquare == other.StartingSquare &&
                   TargetSquare == other.TargetSquare &&
                   PromotionPiece == other.PromotionPiece;
        }

        /// <summary>
        /// Determines whether this move is equal to another object.
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is Move other && Equals(other);
        }

        /// <summary>
        /// Returns a hash code for this move.
        /// </summary>
        public override int GetHashCode()
        {
            return HashCode.Combine(StartingSquare, TargetSquare, PromotionPiece);
        }

        public static bool operator ==(Move left, Move right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(Move left, Move right)
        {
            return !left.Equals(right);
        }
    }
}
