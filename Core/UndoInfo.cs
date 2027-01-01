namespace Blaze.Core
{
    /// <summary>
    /// Stores the information required to undo a chess move.
    /// </summary>
    public readonly struct UndoInfo
    {
        public Piece MovingPiece { get; }
        public Piece CapturedPiece { get; }

        public PieceType PromotionPieceType { get; }

        public CastlingRights PreviousCastlingRights { get; }
        public Square PreviousEnPassantSquare { get; }

        public int PreviousHalfmoveClock { get; }
        public int PreviousFullmoveNumber { get; }
        public ulong PreviousZobristKey { get; }

        public UndoInfo(Piece movingPiece, Piece capturedPiece, PieceType promotionPieceType, CastlingRights previousCastlingRights, Square previousEnPassantSquare, int previousHalfmoveClock, int previousFullmoveNumber, ulong previousZobristKey)
        {
            MovingPiece = movingPiece;
            CapturedPiece = capturedPiece;
            PromotionPieceType = promotionPieceType;
            PreviousCastlingRights = previousCastlingRights;
            PreviousEnPassantSquare = previousEnPassantSquare;
            PreviousHalfmoveClock = previousHalfmoveClock;
            PreviousFullmoveNumber = previousFullmoveNumber;
            PreviousZobristKey = previousZobristKey;
        }
    }
}