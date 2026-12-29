namespace Blaze.Core.MoveGen
{
    /// <summary>
    /// Generates legal chess moves and provides Perft functionality for testing move generation.
    /// </summary>
    public static class MoveGenerator
    {
        /// <summary>
        /// Generates all legal moves for the side to move.
        /// </summary>
        public static Move[] GenerateLegalMoves(Position position)
        {
            // Allocate space for the generated moves.
            Move[] moves = new Move[256];
            int count = 0;

            // Generate moves for each piece type.
            GeneratePawnMoves(position, moves, ref count);
            GenerateKnightMoves(position, moves, ref count);
            GenerateKingMoves(position, moves, ref count);
            GenerateSlidingMoves(position, moves, ref count);

            // Resize the array to contain only the generated moves.
            Array.Resize(ref moves, count);

            return moves;
        }

        /// <summary>
        /// Generates all pseudo-legal moves for the current side's pawns.
        /// Moves that land on friendly occupied squares are excluded.
        /// </summary>
        private static void GeneratePawnMoves(Position position, Move[] moves, ref int count)
        {
            ulong pawns = position.board.GetPieceBitboard(PieceType.Pawn, position.SideToMove);
            ulong opponentPieces = position.board.GetOccupancy(position.SideToMove == Color.White ? Color.Black : Color.White);

            int pushDirection = position.SideToMove == Color.White ? 8 : -8;
            ulong occupied = position.board.Occupied;

            GeneratePawnCaptures(position, opponentPieces, pawns, moves, ref count);
            GeneratePawnSinglePushes(position, pushDirection, occupied, pawns, moves, ref count);
            GeneratePawnDoublePushes(position, pushDirection, occupied, pawns, moves, ref count);
            GeneratePawnPromotions(position, pushDirection, occupied, opponentPieces, pawns, moves, ref count);
            GenerateEnPassantCaptures(position, pawns, moves, ref count);   

        }

        /// <summary>
        /// Generates non-promotions pawn pushes.
        /// </summary>
        private static void GeneratePawnSinglePushes(Position position, int pushDirection, ulong occupied, ulong pawns, Move[] moves, ref int count)
        {
            // Promotions are handled separately, so we only consider pawns that are not on the promotion rank.
            ulong promotionRankMask = position.SideToMove == Color.White ? Bitboard.Rank7 : Bitboard.Rank2;
            ulong movablePawns = pawns & ~promotionRankMask;

            // Loop over all pawn squares and generate moves for each.
            while (movablePawns != 0)
            {
                Square pawnSquare = Bitboard.PopLeastSignificantBit(ref movablePawns);
                Square targetSquare = new(pawnSquare.Index + pushDirection);

                if (!Bitboard.Contains(occupied, targetSquare))
                {
                    moves[count++] = new Move(pawnSquare, targetSquare);
                }
            }
        }

        /// <summary>
        /// Generates double-square pawn advances from the starting rank.
        /// </summary>
        private static void GeneratePawnDoublePushes(Position position, int pushDirection, ulong occupied, ulong pawns, Move[] moves, ref int count)
        {
            // Pawns can only double push from their starting rank, so we filter for those pawns.
            ulong startingRankMask = position.SideToMove == Color.White ? Bitboard.Rank2 : Bitboard.Rank7;
            ulong pawnsOnStartingRank = pawns & startingRankMask;

            // Loop over all pawn squares and generate moves for each.
            while (pawnsOnStartingRank != 0)
            {
                Square pawnSquare = Bitboard.PopLeastSignificantBit(ref pawnsOnStartingRank);
                Square intermediateSquare = new(pawnSquare.Index + pushDirection);
                Square targetSquare = new(pawnSquare.Index + 2 * pushDirection);

                if (!Bitboard.Contains(occupied, intermediateSquare) && !Bitboard.Contains(occupied, targetSquare))
                {
                    moves[count++] = new Move(pawnSquare, targetSquare);
                }

            }
        }

        /// <summary>
        /// Generates non-promotions pawn captures.
        /// </summary>
        private static void GeneratePawnCaptures(Position position, ulong opponentPieces, ulong pawns, Move[] moves, ref int count)
        {
            ulong[] pawnAttacks = position.SideToMove == Color.White ? MoveTables.WhitePawnAttacks : MoveTables.BlackPawnAttacks;

            // Promotions are handled separately, so we only consider pawns that are not on the promotion rank.
            ulong promotionRankMask = position.SideToMove == Color.White ? Bitboard.Rank7 : Bitboard.Rank2;
            ulong moveablePawns = pawns & ~promotionRankMask;

            // Loop over all pawn squares and generate captures for each.
            while (moveablePawns != 0)
            {
                Square pawnSquare = Bitboard.PopLeastSignificantBit(ref moveablePawns);

                // Can only capture on squares occupied by opponent pieces.
                ulong attacks = pawnAttacks[pawnSquare.Index] & opponentPieces;
                while (attacks != 0)
                {
                    Square targetSquare = Bitboard.PopLeastSignificantBit(ref attacks);
                    moves[count++] = new Move(pawnSquare, targetSquare);
                }
            }
        }

        /// <summary>
        /// Generates promotions pawn pushes and captures
        /// </summary>
        private static void GeneratePawnPromotions(Position position, int pushDirection, ulong occupied, ulong opponentPieces, ulong pawns, Move[] moves, ref int count)
        {
            ulong[] pawnAttacks = position.SideToMove == Color.White ? MoveTables.WhitePawnAttacks : MoveTables.BlackPawnAttacks;
            ulong promotionRank = position.SideToMove == Color.White ? Bitboard.Rank7 : Bitboard.Rank2;
            ulong pawnsOnPromotionRank = pawns & promotionRank;

            while (pawnsOnPromotionRank != 0)
            {
                Square pawnSquare = Bitboard.PopLeastSignificantBit(ref pawnsOnPromotionRank);

                // Pawn Pushes
                Square TargetSquare = new Square(pawnSquare.Index + pushDirection);

                if (!Bitboard.Contains(occupied, TargetSquare))
                {
                    moves[count++] = new Move(pawnSquare, TargetSquare, PieceType.Knight);
                    moves[count++] = new Move(pawnSquare, TargetSquare, PieceType.Bishop);
                    moves[count++] = new Move(pawnSquare, TargetSquare, PieceType.Rook);
                    moves[count++] = new Move(pawnSquare, TargetSquare, PieceType.Queen);
                }


                // Pawn Captures
                ulong captures = pawnAttacks[pawnSquare.Index] & opponentPieces;
                while (captures != 0)
                {
                    Square targetSquare = Bitboard.PopLeastSignificantBit(ref captures);
                    moves[count++] = new Move(pawnSquare, targetSquare, PieceType.Knight);
                    moves[count++] = new Move(pawnSquare, targetSquare, PieceType.Bishop);
                    moves[count++] = new Move(pawnSquare, targetSquare, PieceType.Rook);
                    moves[count++] = new Move(pawnSquare, targetSquare, PieceType.Queen);
                }
            }
        }

        /// <summary>
        /// Generates en passant pawn captures
        /// </summary>
        private static void GenerateEnPassantCaptures(Position position, ulong pawns, Move[] moves, ref int count)
        {
            if (position.EnPassantSquare == Square.None)
                return;

            ulong opponentPawnAttacks = (position.SideToMove == Color.White ? MoveTables.BlackPawnAttacks : MoveTables.WhitePawnAttacks)[position.EnPassantSquare.Index];

            ulong availablePawnsToEnPassant = opponentPawnAttacks & pawns;

            //There can only be a maximum of two pawns that can capture en passant, so we can safely loop over them.
            while (availablePawnsToEnPassant != 0)
            {
                Square pawnSquare = Bitboard.PopLeastSignificantBit(ref availablePawnsToEnPassant);
                moves[count++] = new Move(pawnSquare, position.EnPassantSquare);
            }
        }

        /// <summary>
        /// Generates all pseudo-legal moves for the current side's knights.
        /// Moves that land on friendly occupied squares are excluded.
        /// </summary>
        private static void GenerateKnightMoves(Position position, Move[] moves, ref int count)
        {
            ulong knights = position.board.GetPieceBitboard(PieceType.Knight, position.SideToMove);

            ulong friendlyPieces = position.board.GetOccupancy(position.SideToMove);

            // Loop over all knight squares and generate moves for each.
            while (knights != 0)
            {
                Square knightSquare = Bitboard.PopLeastSignificantBit(ref knights);

                // Exclude squares occupied by friendly pieces.
                ulong attacks = MoveTables.KnightAttacks[knightSquare.Index] & ~friendlyPieces;

                // Process each available destination square.
                while (attacks != 0)
                {
                    Square targetSquare = Bitboard.PopLeastSignificantBit(ref attacks);

                    moves[count++] = new Move(knightSquare, targetSquare);
                }
            }
        }

        /// <summary>
        /// Generates all pseudo-legal moves for the current side's king.
        /// Moves that land on friendly occupied squares are excluded.
        /// </summary>
        private static void GenerateKingMoves(Position position, Move[] moves, ref int count)
        {
            ulong king = position.board.GetPieceBitboard(PieceType.King, position.SideToMove);

            //TODO add back when legal move generation is finished
            //if (Bitboard.Count(king) != 1)
            //    throw new InvalidOperationException($"There should be exactly one king on the board. instead found {Bitboard.Count(king)} on position {Fen.Generate(position)}");

            ulong friendlyPieces = position.board.GetOccupancy(position.SideToMove);

            //There should only be one king, so we can safely pop the least significant bit to get its square.
            while (king != 0)
            {
                Square kingSquare = Bitboard.PopLeastSignificantBit(ref king);
                // Exclude squares occupied by friendly pieces.
                ulong attacks = MoveTables.KingAttacks[kingSquare.Index] & ~friendlyPieces;
                // Process each available destination square.
                while (attacks != 0)
                {
                    Square targetSquare = Bitboard.PopLeastSignificantBit(ref attacks);
                    moves[count++] = new Move(kingSquare, targetSquare);
                }
            }
        }

        /// <summary>
        /// Generates all pseudo-legal moves for the current side's sliding pieces (bishop, rook, queen)
        /// using precomputed attacks and magic bitboards.
        /// Moves that land on friendly occupied squares are excluded.
        /// </summary>
        private static void GenerateSlidingMoves(Position position, Move[] moves, ref int count)
        {
            // Since the queen moves like a bishop and a rook, no need to add a separate case for it.
            // We can just combine the bitboards for bishops and rooks to get all sliding pieces.
            ulong diagonalSliders = position.board.GetPieceBitboard(PieceType.Bishop, position.SideToMove) | position.board.GetPieceBitboard(PieceType.Queen, position.SideToMove);
            ulong orthogonalSliders = position.board.GetPieceBitboard(PieceType.Rook, position.SideToMove) | position.board.GetPieceBitboard(PieceType.Queen, position.SideToMove);
            
            ulong friendlyPieces = position.board.GetOccupancy(position.SideToMove);
            ulong occupied = position.board.Occupied;

            while (diagonalSliders != 0)
            {
                Square pieceSquare = Bitboard.PopLeastSignificantBit(ref diagonalSliders);
                ulong attacks = MagicBitboards.GetBishopAttacks(pieceSquare, occupied) & ~friendlyPieces;
                while (attacks != 0)
                {
                    Square targetSquare = Bitboard.PopLeastSignificantBit(ref attacks);
                    moves[count++] = new Move(pieceSquare, targetSquare);
                }
            }

            while (orthogonalSliders != 0)
            {
                Square pieceSquare = Bitboard.PopLeastSignificantBit(ref orthogonalSliders);
                ulong attacks = MagicBitboards.GetRookAttacks(pieceSquare, occupied) & ~friendlyPieces;
                while (attacks != 0)
                {
                    Square targetSquare = Bitboard.PopLeastSignificantBit(ref attacks);
                    moves[count++] = new Move(pieceSquare, targetSquare);
                }
            }
        }

        

        /// <summary>
        /// Performs a recursive Perft test to count the number of
        /// move sequences available up to the specified depth.
        /// </summary>
        /// <returns>The total number of leaf nodes reached.</returns>
        public static ulong PerformPerftTest(Position position, int depth)
        {
            Move[] moves = GenerateLegalMoves(position);

            // At depth one, each generated move represents one leaf node, so return the count of moves directly.
            if (depth == 1)
                return (ulong)moves.Length;

            ulong nodes = 0;

            foreach (Move move in moves)
            {
                position.MakeMove(move);
                nodes += PerformPerftTest(position, depth - 1);
                position.UndoMove(move);
            }

            return nodes;
        }
    }
}
