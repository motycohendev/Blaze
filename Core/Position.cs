using Blaze.Core.MoveGen;

namespace Blaze.Core
{
    public class Position
    {
        public Board board { get; } = new();

        public Color SideToMove { get; internal set; } = Color.White;

        public CastlingRights CastlingRights { get; internal set; }

        // If there is no en passant target, value is Square.None
        public Square EnPassantSquare { get; internal set; } = Square.None;

        public int HalfmoveClock { get; internal set; }

        public int FullmoveNumber { get; internal set; } = 1;
        public ulong ZobristKey { get; internal set; } = 0;
        public static Dictionary<ulong, int> ZobristHistory { get; } = new Dictionary<ulong, int>();

        private readonly Stack<UndoInfo> undoStack = new();

        public bool isDraw()
        {
            return isDrawByFiftyMoveRule() || isDrawByInsufficientMaterial() || isDrawByThreefoldRepetition();
        }

        private bool isDrawByFiftyMoveRule()
        {
            return HalfmoveClock >= 100;
        }

        private bool isDrawByInsufficientMaterial()
        {
            int whitePieces = 0;
            int blackPieces = 0;
            for (int type = 1; type <= 6; type++)
            {
                whitePieces += Bitboard.Count(board.GetPieceBitboard((PieceType)type, Color.White));
                blackPieces += Bitboard.Count(board.GetPieceBitboard((PieceType)type, Color.Black));
            }
            // Only kings left
            if (whitePieces == 1 && blackPieces == 1)
                return true;
            // King and bishop vs king
            if ((whitePieces == 2 && blackPieces == 1) || (whitePieces == 1 && blackPieces == 2))
            {
                if (Bitboard.Count(board.GetPieceBitboard(PieceType.Bishop, Color.White)) == 1 ||
                    Bitboard.Count(board.GetPieceBitboard(PieceType.Bishop, Color.Black)) == 1)
                {
                    return true;
                }
            }
            // King and knight vs king
            if ((whitePieces == 2 && blackPieces == 1) || (whitePieces == 1 && blackPieces == 2))
            {
                if (Bitboard.Count(board.GetPieceBitboard(PieceType.Knight, Color.White)) == 1 ||
                    Bitboard.Count(board.GetPieceBitboard(PieceType.Knight, Color.Black)) == 1)
                {
                    return true;
                }
            }
            return false;
        }

        private bool isDrawByThreefoldRepetition()
        {
            foreach (var entry in ZobristHistory)
            {
                if (entry.Value >= 3)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Makes a move on the board and updates all the relevent information
        /// </summary>
        public void MakeMove(Move move)
        {
            if (ZobristKey == 0)
            {
                ZobristKey = Zobrist.CalculateHash(this);
                ZobristHistory.Add(ZobristKey, 1);
            }

            if (move.IsNone)
                throw new ArgumentException("Cannot make an empty move.", nameof(move));
            if (move.StartingSquare == move.TargetSquare)
                throw new ArgumentException("Starting square and target square cannot be the same.", nameof(move));

            Piece CapturedPiece = board.GetPieceAt(move.TargetSquare);
            Piece MovingPiece = board.GetPieceAt(move.StartingSquare);

            UndoInfo undoInfo = new(MovingPiece, CapturedPiece, move.PromotionPiece, CastlingRights, EnPassantSquare, HalfmoveClock, FullmoveNumber, ZobristKey);

            // Capture
            if (CapturedPiece != Piece.None)
            {
                board.RemovePiece(CapturedPiece, move.TargetSquare);

                if (CapturedPiece.Type == PieceType.Rook)
                {
                    if (move.TargetSquare.ToString() == "a1")
                    {
                        this.CastlingRights = this.CastlingRights & ~CastlingRights.WhiteQueenSide;
                    }
                    else if (move.TargetSquare.ToString() == "h1")
                    {
                        this.CastlingRights = this.CastlingRights & ~CastlingRights.WhiteKingSide;
                    }
                    else if (move.TargetSquare.ToString() == "a8")
                    {
                        this.CastlingRights = this.CastlingRights & ~CastlingRights.BlackQueenSide;
                    }
                    else if (move.TargetSquare.ToString() == "h8")
                    {
                        this.CastlingRights = this.CastlingRights & ~CastlingRights.BlackKingSide;
                    }
                }
            }
            else if (MovingPiece.Type != PieceType.Pawn)
            {
                HalfmoveClock++;
            }

            board.MovePiece(move.StartingSquare, move.TargetSquare);

            // Promotion
            if (move.PromotionPiece != PieceType.None)
            {
                board.RemovePiece(MovingPiece, move.TargetSquare);
                board.AddPiece(new Piece(move.PromotionPiece, MovingPiece.Color), move.TargetSquare);
            }

            // En passant
            if (MovingPiece.Type == PieceType.Pawn && move.TargetSquare == EnPassantSquare)
            {
                int capturedPawnRank = SideToMove == Color.White ? move.TargetSquare.Rank - 1 : move.TargetSquare.Rank + 1;
                Square capturedPawnSquare = new Square(capturedPawnRank, move.TargetSquare.File);
                Piece capturedPawn = board.GetPieceAt(capturedPawnSquare);

                if (capturedPawn.Type != PieceType.Pawn || capturedPawn.Color == SideToMove)
                {
                    Engine.DisplayPosition();
                    throw new InvalidOperationException($"Invalid en passant capture. {move.ToString()}");
                }

                board.RemovePiece(capturedPawn, capturedPawnSquare);
                HalfmoveClock = 0;
            }

            // Revoke castling rights
            if (MovingPiece.Type == PieceType.King)
            {
                CastlingRights rights = SideToMove == Color.White ? (CastlingRights.WhiteKingSide | CastlingRights.WhiteQueenSide) : (CastlingRights.BlackKingSide | CastlingRights.BlackQueenSide);
                this.CastlingRights = this.CastlingRights & ~rights;
            }
            else if (MovingPiece.Type == PieceType.Rook)
            {
                if (move.StartingSquare.ToString() == "a1") 
                {
                    this.CastlingRights = this.CastlingRights & ~CastlingRights.WhiteQueenSide;
                }
                else if (move.StartingSquare.ToString() == "h1")
                {
                    this.CastlingRights = this.CastlingRights & ~CastlingRights.WhiteKingSide;
                }
                if (move.StartingSquare.ToString() == "a8")
                {
                    this.CastlingRights = this.CastlingRights & ~CastlingRights.BlackQueenSide;
                }
                if (move.StartingSquare.ToString() == "h8")
                {
                    this.CastlingRights = this.CastlingRights & ~CastlingRights.BlackKingSide;
                }
            }

            //Castling 
            if (MovingPiece.Type == PieceType.King && Math.Abs(move.StartingSquare.File - move.TargetSquare.File) == 2)
            {
                CastlingRights rights = SideToMove == Color.White ? (CastlingRights.WhiteKingSide | CastlingRights.WhiteQueenSide) : (CastlingRights.BlackKingSide | CastlingRights.BlackQueenSide);
                this.CastlingRights = this.CastlingRights & ~rights;

                int rookStartingFile = move.TargetSquare.File == 6 ? 7 : 0;
                int rookTargetFile = move.TargetSquare.File == 6 ? 5 : 3;
                Square rookStartingSquare = new Square(move.StartingSquare.Rank, rookStartingFile);
                Square rookTargetSquare = new Square(move.StartingSquare.Rank, rookTargetFile);
                board.MovePiece(rookStartingSquare, rookTargetSquare);
            }

            // Double pawn push
            if (MovingPiece.Type == PieceType.Pawn && Math.Abs(move.StartingSquare.Rank - move.TargetSquare.Rank) == 2)
            {
                int enPassantRank = (move.StartingSquare.Rank + move.TargetSquare.Rank) / 2;
                EnPassantSquare = new Square(enPassantRank, move.StartingSquare.File);
            }
            else
            {
                EnPassantSquare = Square.None;
            }

            if (SideToMove == Color.Black)
            {
                FullmoveNumber++;
            }

            SideToMove = SideToMove == Color.White ? Color.Black : Color.White;
            ZobristKey = Zobrist.CalculateHash(this);
            if (ZobristHistory.ContainsKey(ZobristKey))
            {
                ZobristHistory[ZobristKey]++;
            }
            else
            {
                ZobristHistory[ZobristKey] = 1;
            }
            undoStack.Push(undoInfo);
        }

        /// <summary>
        /// Unmakes a move on the board and updates all the relevent information
        /// </summary>
        public void UndoMove(Move move)
        {
            if (undoStack.Count == 0)
                throw new InvalidOperationException("There are no moves to undo.");


            UndoInfo undoInfo = undoStack.Pop();

            // Promotion
            if (undoInfo.PromotionPieceType != PieceType.None)
            {
                board.RemovePiece(new Piece(undoInfo.PromotionPieceType, undoInfo.MovingPiece.Color), move.TargetSquare);
                board.AddPiece(undoInfo.MovingPiece, move.TargetSquare);
            }

            board.MovePiece(move.TargetSquare, move.StartingSquare);

            // Capture
            if (undoInfo.CapturedPiece != Piece.None)
            {
                board.AddPiece(undoInfo.CapturedPiece, move.TargetSquare);
            }

            // En passant
            if (undoInfo.MovingPiece.Type == PieceType.Pawn && move.TargetSquare == undoInfo.PreviousEnPassantSquare)
            {
                int capturedPawnRank = SideToMove == Color.Black ? move.TargetSquare.Rank - 1 : move.TargetSquare.Rank + 1;
                Square capturedPawnSquare = new Square(capturedPawnRank, move.TargetSquare.File);
                Piece capturedPawn = new Piece(PieceType.Pawn, SideToMove);

                board.AddPiece(capturedPawn, capturedPawnSquare);
            }

            //Castling
            if (undoInfo.MovingPiece.Type == PieceType.King && Math.Abs(move.StartingSquare.File - move.TargetSquare.File) == 2)
            {
                int rookStartingFile = move.TargetSquare.File == 6 ? 7 : 0;
                int rookTargetFile = move.TargetSquare.File == 6 ? 5 : 3;
                Square rookStartingSquare = new Square(move.StartingSquare.Rank, rookStartingFile);
                Square rookTargetSquare = new Square(move.StartingSquare.Rank, rookTargetFile);
                board.MovePiece(rookTargetSquare, rookStartingSquare);
            }

            SideToMove = SideToMove == Color.White ? Color.Black : Color.White;
            FullmoveNumber = undoInfo.PreviousFullmoveNumber;
            HalfmoveClock = undoInfo.PreviousHalfmoveClock;
            EnPassantSquare = undoInfo.PreviousEnPassantSquare;
            CastlingRights = undoInfo.PreviousCastlingRights;
            ZobristHistory[ZobristKey]--;
            ZobristKey = undoInfo.PreviousZobristKey;

        }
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