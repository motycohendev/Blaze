namespace Blaze.Core
{
    public class Position
    {
        public Board Board { get; } = new();

        public Color SideToMove { get; internal set; } = Color.White;

        public CastlingRights CastlingRights { get; internal set; }

        // If there is no en passant target, value is Square.None
        public Square EnPassantSquare { get; internal set; } = Square.None;

        public int HalfmoveClock { get; internal set; }

        public int FullmoveNumber { get; internal set; } = 1;
    }

    [Flags]
    public enum CastlingRights : byte
    {
        None = 0,

        WhiteKingSide = 1 << 0,
        WhiteQueenSide = 1 << 1,

        BlackKingSide = 1 << 2,
        BlackQueenSide = 1 << 3,

        All = WhiteKingSide | WhiteQueenSide |
              BlackKingSide | BlackQueenSide
    }
}