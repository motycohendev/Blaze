namespace Blaze.Core
{
    /// <summary>
    /// Represents a chess piece with a type and color.
    /// </summary>
    public readonly struct Piece : IEquatable<Piece>
    {
        public PieceType Type { get; }
        public Color Color { get; }

        public bool IsNone => Type == PieceType.None;

        public Piece(PieceType type, Color color)
        {
            Type = type;
            Color = color;
        }

        /// <summary>
        /// Represents an empty piece.
        /// </summary>
        public static Piece None => default;

        /// <summary>
        /// Returns the zero-based index of a piece in the range 0-11.
        /// </summary>
        public static int GetIndex(Piece piece)
        {
            return GetIndex(piece.Type, piece.Color);
        }

        /// <summary>
        /// Returns the zero-based index of a piece based on its type and color.
        /// </summary>
        public static int GetIndex(PieceType type, Color color)
        {
            if (type < PieceType.Pawn || type > PieceType.King)
                throw new ArgumentOutOfRangeException(nameof(type));

            if (color != Color.White && color != Color.Black)
                throw new ArgumentOutOfRangeException(nameof(color));

            return (int)color * 6 + (int)type - 1;
        }

        /// <summary>
        /// Determines whether this piece is equal to another piece.
        /// </summary>
        public bool Equals(Piece other)
        {
            return Type == other.Type && Color == other.Color;
        }

        /// <summary>
        /// Determines whether this piece is equal to another object.
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is Piece other && Equals(other);
        }

        /// <summary>
        /// Returns a hash code for this piece.
        /// </summary>
        public override int GetHashCode()
        {
            return HashCode.Combine(Type, Color);
        }

        public static bool operator ==(Piece left, Piece right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(Piece left, Piece right)
        {
            return !left.Equals(right);
        }
    }

    public enum PieceType
    {
        None = 0,
        Pawn = 1,
        Knight = 2,
        Bishop = 3,
        Rook = 4,
        Queen = 5,
        King = 6
    }

    public enum Color
    {
        White = 0,
        Black = 1
    }
}