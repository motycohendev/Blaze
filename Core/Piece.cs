namespace Blaze.Core
{
    /// <summary>
    /// Represents a chess piece with a type and color.
    /// </summary>
    public readonly struct Piece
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
        /// Represents an empty square.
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