namespace Blaze.Core
{
    /// <summary>
    /// Stores the information required to undo a chess move.
    /// </summary>
    public readonly struct UndoInfo
    {
        public Piece MovingPiece { get; }
        public Piece CapturedPiece { get; }

        public CastlingRights PreviousCastlingRights { get; }
        public Square PreviousEnPassantSquare { get; }

        public int PreviousHalfmoveClock { get; }
        public int PreviousFullmoveNumber { get; }

        public UndoInfo(Piece movingPiece, Piece capturedPiece, CastlingRights previousCastlingRights, Square previousEnPassantSquare, int previousHalfmoveClock, int previousFullmoveNumber)
        {
            MovingPiece = movingPiece;
            CapturedPiece = capturedPiece;
            PreviousCastlingRights = previousCastlingRights;
            PreviousEnPassantSquare = previousEnPassantSquare;
            PreviousHalfmoveClock = previousHalfmoveClock;
            PreviousFullmoveNumber = previousFullmoveNumber;
        }
    }
}