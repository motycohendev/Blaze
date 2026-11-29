namespace Blaze.Core
{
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

        public static Piece None => default;
    }
    
    public enum PieceType
    {
        None = 0,
        Pawn,
        Knight,
        Bishop,
        Rook,
        Queen,
        King
    }

    public enum Color
    {
        White = 0,
        Black
    }
}