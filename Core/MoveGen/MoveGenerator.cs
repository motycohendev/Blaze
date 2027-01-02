using System.Numerics;

namespace Blaze.Core.MoveGen
{
    /// <summary>
    /// Generates legal chess moves and provides Perft functionality for testing move generation.
    /// </summary>
    public static class MoveGenerator
    {

        private static int numCheckers;
        // A bitboard representing all the squares that we "can" move to, used to filter for captures only during quiescence.
        private static ulong movementMask;

        /// <summary>
        /// Generates all legal moves for the side to move.
        /// </summary>
        public static int GenerateLegalMoves(Position position, ref Span<Move> moves, bool generateCapturesOnly = false)
        {
            int count = 0;

            Square kingSquare = Bitboard.GetLeastSignificantSquare(position.board.GetPieceBitboard(PieceType.King, position.SideToMove));
            Color enemyColor = position.SideToMove == Color.White ? Color.Black : Color.White;

            ulong opponentAttacks = GetOpponentAttacks(position);
            ulong checkers = ComputeCheckers(position, kingSquare, enemyColor);
            numCheckers = BitOperations.PopCount(checkers);

            Span<ulong> pinLines = stackalloc ulong[64];
            ComputePins(position, kingSquare, enemyColor, out ulong pinned, pinLines);

            GenerateKingMoves(position, moves, ref count, kingSquare, opponentAttacks, numCheckers > 0);

            // If in double check we can only move our king
            if (numCheckers > 1)
            {
                moves = moves.Slice(0, count);
                return moves.Length;
            }

            // all the squares a non-king piece is allowed to move to.
            // If we are in check its all the squares between the checker and the king (if the checker is a slider piece) and the checker square
            // Otherwise its a full bitboard, because we can move everywhere.
            movementMask = ulong.MaxValue;
            ulong checkMask = ulong.MaxValue;
            if (numCheckers == 1)
            {
                Square checkerSquare = Bitboard.GetLeastSignificantSquare(checkers);
                checkMask = checkers | Bitboard.GetSquaresBetween(kingSquare, checkerSquare);
            }
            else if (generateCapturesOnly)
            {
                movementMask = position.board.GetOccupancy(enemyColor);
            }
            GeneratePawnMoves(position, moves, ref count, checkMask, pinned, pinLines);
            GenerateKnightMoves(position, moves, ref count, checkMask, pinned);
            GenerateSlidingMoves(position, moves, ref count, checkMask, pinned, pinLines);

            moves = moves.Slice(0, count);
            return count;
        }

        public static bool IsInCheck() => numCheckers > 0;

        /// <summary>
        /// Generates all pseudo-legal moves for the current side's pawns.
        /// Moves that land on friendly occupied squares are excluded.
        /// </summary>
        private static void GeneratePawnMoves(Position position, Span<Move> moves, ref int count, ulong checkMask, ulong pinned, Span<ulong> pinLines)
        {
            ulong pawns = position.board.GetPieceBitboard(PieceType.Pawn, position.SideToMove);
            ulong opponentPieces = position.board.GetOccupancy(position.SideToMove == Color.White ? Color.Black : Color.White);

            int pushDirection = position.SideToMove == Color.White ? 8 : -8;
            ulong occupied = position.board.Occupied;

            // During quiescence search, we only want to generate captures, so we can skip the pawn pushes.
            if (movementMask != ulong.MaxValue) {
                GeneratePawnSinglePushes(position, pushDirection, occupied, pawns, moves, ref count, checkMask, pinned, pinLines);
                GeneratePawnDoublePushes(position, pushDirection, occupied, pawns, moves, ref count, checkMask, pinned, pinLines);
            }
            GeneratePawnCaptures(position, opponentPieces, pawns, moves, ref count, checkMask, pinned, pinLines);

            GeneratePawnPromotions(position, pushDirection, occupied, opponentPieces, pawns, moves, ref count, checkMask, pinned, pinLines);
            GenerateEnPassantCaptures(position, pawns, moves, ref count, checkMask, pinned, pinLines);   

        }

        /// <summary>
        /// Generates non-promotions pawn pushes.
        /// </summary>
        private static void GeneratePawnSinglePushes(Position position, int pushDirection, ulong occupied, ulong pawns, Span<Move> moves, ref int count, ulong checkMask, ulong pinned, Span<ulong> pinLines)
        {
            // Promotions are handled separately, so we only consider pawns that are not on the promotion rank.
            ulong promotionRankMask = position.SideToMove == Color.White ? Bitboard.Rank7 : Bitboard.Rank2;
            ulong movablePawns = pawns & ~promotionRankMask;

            // Loop over all pawn squares and generate moves for each.
            while (movablePawns != 0)
            {
                Square pawnSquare = Bitboard.PopLeastSignificantBit(ref movablePawns);
                Square targetSquare = new(pawnSquare.Index + pushDirection);

                if (!Bitboard.Contains(occupied, targetSquare) && Bitboard.Contains(checkMask, targetSquare) &&
                    (!Bitboard.Contains(pinned, pawnSquare) || Bitboard.Contains(pinLines[pawnSquare.Index], targetSquare)))
                {
                        moves[count++] = new Move(pawnSquare, targetSquare);
                }
            }
        }

        /// <summary>
        /// Generates double-square pawn advances from the starting rank.
        /// </summary>
        private static void GeneratePawnDoublePushes(Position position, int pushDirection, ulong occupied, ulong pawns, Span<Move> moves, ref int count, ulong checkMask, ulong pinned, Span<ulong> pinLines)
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

                if (!Bitboard.Contains(occupied, intermediateSquare) && !Bitboard.Contains(occupied, targetSquare) && Bitboard.Contains(checkMask, targetSquare)
                    && (!Bitboard.Contains(pinned, pawnSquare) || Bitboard.Contains(pinLines[pawnSquare.Index], targetSquare)))
                {
                    moves[count++] = new Move(pawnSquare, targetSquare);
                }

            }
        }

        /// <summary>
        /// Generates non-promotions pawn captures.
        /// </summary>
        private static void GeneratePawnCaptures(Position position, ulong opponentPieces, ulong pawns, Span<Move> moves, ref int count, ulong checkMask, ulong pinned, Span<ulong> pinLines)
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
                ulong attacks = pawnAttacks[pawnSquare.Index] & opponentPieces & checkMask;
                while (attacks != 0)
                {
                    Square targetSquare = Bitboard.PopLeastSignificantBit(ref attacks);
                    if (!Bitboard.Contains(pinned, pawnSquare) || Bitboard.Contains(pinLines[pawnSquare.Index], targetSquare))
                        moves[count++] = new Move(pawnSquare, targetSquare);
                }
            }
        }

        /// <summary>
        /// Generates promotions pawn pushes and captures
        /// </summary>
        private static void GeneratePawnPromotions(Position position, int pushDirection, ulong occupied, ulong opponentPieces, ulong pawns, Span<Move> moves, ref int count, ulong checkMask, ulong pinned, Span<ulong> pinLines)
        {
            ulong[] pawnAttacks = position.SideToMove == Color.White ? MoveTables.WhitePawnAttacks : MoveTables.BlackPawnAttacks;
            ulong promotionRank = position.SideToMove == Color.White ? Bitboard.Rank7 : Bitboard.Rank2;
            ulong pawnsOnPromotionRank = pawns & promotionRank;

            while (pawnsOnPromotionRank != 0)
            {
                Square pawnSquare = Bitboard.PopLeastSignificantBit(ref pawnsOnPromotionRank);

                // Pawn Captures
                ulong captures = pawnAttacks[pawnSquare.Index] & opponentPieces & checkMask;
                while (captures != 0)
                {
                    Square capturedSquare = Bitboard.PopLeastSignificantBit(ref captures);
                    if (!Bitboard.Contains(pinned, pawnSquare) || Bitboard.Contains(pinLines[pawnSquare.Index], capturedSquare))
                    {
                        moves[count++] = new Move(pawnSquare, capturedSquare, PieceType.Knight);
                        moves[count++] = new Move(pawnSquare, capturedSquare, PieceType.Bishop);
                        moves[count++] = new Move(pawnSquare, capturedSquare, PieceType.Rook);
                        moves[count++] = new Move(pawnSquare, capturedSquare, PieceType.Queen);
                    }
                }

                if (movementMask != ulong.MaxValue)
                    continue;
                // Pawn Pushes
                Square targetSquare = new Square(pawnSquare.Index + pushDirection);

                if (!Bitboard.Contains(occupied, targetSquare) && Bitboard.Contains(checkMask, targetSquare) &&
                    (!Bitboard.Contains(pinned, pawnSquare) || Bitboard.Contains(pinLines[pawnSquare.Index], targetSquare)))
                {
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
        private static void GenerateEnPassantCaptures(Position position, ulong pawns, Span<Move> moves, ref int count, ulong checkMask, ulong pinned, Span<ulong> pinLines)
        {
            if (position.EnPassantSquare == Square.None)
                return;

            ulong opponentPawnAttacks =
                (position.SideToMove == Color.White
                    ? MoveTables.BlackPawnAttacks
                    : MoveTables.WhitePawnAttacks)[position.EnPassantSquare.Index];

            ulong availablePawnsToEnPassant = opponentPawnAttacks & pawns;

            while (availablePawnsToEnPassant != 0)
            {
                Square pawnSquare = Bitboard.PopLeastSignificantBit(ref availablePawnsToEnPassant);

                if (IsEnPassantLegal(position, pawnSquare, position.EnPassantSquare))
                {
                    moves[count++] = new Move(pawnSquare, position.EnPassantSquare);
                }
            }
        }

        private static bool IsEnPassantLegal(Position position, Square pawnSquare, Square targetSquare)
        {
            Color us = position.SideToMove;
            Color them = us == Color.White ? Color.Black : Color.White;

            int capturedPawnRank = us == Color.White
                ? targetSquare.Rank - 1 : targetSquare.Rank + 1;

            Square capturedPawnSquare = new(capturedPawnRank, targetSquare.File);

            ulong occupied = position.board.Occupied;

            // Remove both pawns from their original squares.
            occupied = Bitboard.ClearBit(occupied, pawnSquare);
            occupied = Bitboard.ClearBit(occupied, capturedPawnSquare);

            // Place our pawn on the en passant destination.
            occupied = Bitboard.SetBit(occupied, targetSquare);

            Square kingSquare = Bitboard.GetLeastSignificantSquare(position.board.GetPieceBitboard(PieceType.King, us));

            ulong enemyRooksQueens = position.board.GetPieceBitboard(PieceType.Rook, them) | position.board.GetPieceBitboard(PieceType.Queen, them);

            ulong enemyBishopsQueens = position.board.GetPieceBitboard(PieceType.Bishop, them) | position.board.GetPieceBitboard(PieceType.Queen, them);

            // Check for newly exposed sliding attacks.
            ulong rookAttacks = MagicBitboards.GetRookAttacks(kingSquare, occupied);
            ulong bishopAttacks = MagicBitboards.GetBishopAttacks(kingSquare, occupied);

            return (rookAttacks & enemyRooksQueens) == 0 &&
                   (bishopAttacks & enemyBishopsQueens) == 0;
        }

        /// <summary>
        /// Generates all pseudo-legal moves for the current side's knights.
        /// Moves that land on friendly occupied squares are excluded.
        /// </summary>
        private static void GenerateKnightMoves(Position position, Span<Move> moves, ref int count, ulong checkMask, ulong pinned)
        {
            ulong knights = position.board.GetPieceBitboard(PieceType.Knight, position.SideToMove) & ~pinned;

            ulong friendlyPieces = position.board.GetOccupancy(position.SideToMove);

            // Loop over all knight squares and generate moves for each.
            while (knights != 0)
            {
                Square knightSquare = Bitboard.PopLeastSignificantBit(ref knights);

                // Exclude squares occupied by friendly pieces.
                ulong attacks = MoveTables.KnightAttacks[knightSquare.Index] & ~friendlyPieces & checkMask & movementMask;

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
        private static void GenerateKingMoves(Position position, Span<Move> moves, ref int count, Square kingSquare, ulong opponentAttacks, bool isInCheck)
        {
            ulong friendlyPieces = position.board.GetOccupancy(position.SideToMove);

            // Exclude squares occupied by friendly pieces.
            ulong attacks = MoveTables.KingAttacks[kingSquare.Index] & ~friendlyPieces & ~opponentAttacks & movementMask;
            // Process each available destination square.
            while (attacks != 0)
            {
                Square targetSquare = Bitboard.PopLeastSignificantBit(ref attacks);
                moves[count++] = new Move(kingSquare, targetSquare);
            }

            if (!isInCheck && movementMask == ulong.MaxValue)
                GenerateCastlingMoves(position, moves, ref count, opponentAttacks);
        }

        private static void GenerateCastlingMoves(Position position, Span<Move> moves, ref int count, ulong opponentAttacks)
        {
            ulong king = position.board.GetPieceBitboard(PieceType.King, position.SideToMove);

            Square kingSquare = Bitboard.PopLeastSignificantBit(ref king);

            CastlingRights kingSideCastlingFlag = position.SideToMove == Color.White ? CastlingRights.WhiteKingSide : CastlingRights.BlackKingSide;
            CastlingRights queenSideCastlingFlag = position.SideToMove == Color.White ? CastlingRights.WhiteQueenSide : CastlingRights.BlackQueenSide;

            bool canCastleKingSide = position.CastlingRights.HasFlag(kingSideCastlingFlag);
            bool canCastleQueenSide = position.CastlingRights.HasFlag(queenSideCastlingFlag);

            if (canCastleKingSide)
            {
                Square fSquare = new Square(kingSquare.Rank, 5);
                Square gSquare = new Square(kingSquare.Rank, 6);
                // Check if the squares between the king and rook are empty and not attacked.
                if (position.board.GetPieceAt(fSquare) == Piece.None && position.board.GetPieceAt(gSquare) == Piece.None &&
                    !Bitboard.Contains(opponentAttacks, fSquare) && !Bitboard.Contains(opponentAttacks, gSquare))
                {
                    moves[count++] = new Move(kingSquare, gSquare);
                }
            }
            if (canCastleQueenSide)
            {
                Square dSquare = new Square(kingSquare.Rank, 3);
                Square cSquare = new Square(kingSquare.Rank, 2);
                Square bSquare = new Square(kingSquare.Rank, 1);
                // Check if the squares between the king and rook are empty and not attacked.
                if (position.board.GetPieceAt(dSquare) == Piece.None && position.board.GetPieceAt(cSquare) == Piece.None && position.board.GetPieceAt(bSquare) == Piece.None &&
                    !Bitboard.Contains(opponentAttacks, dSquare) && !Bitboard.Contains(opponentAttacks, cSquare))
                {
                    moves[count++] = new Move(kingSquare, cSquare);
                }
            }
        }

        /// <summary>
        /// Generates all pseudo-legal moves for the current side's sliding pieces (bishop, rook, queen)
        /// using precomputed attacks and magic bitboards.
        /// Moves that land on friendly occupied squares are excluded.
        /// </summary>
        private static void GenerateSlidingMoves(Position position, Span<Move> moves, ref int count, ulong checkMask, ulong pinned, Span<ulong> pinLines)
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
                ulong attacks = MagicBitboards.GetBishopAttacks(pieceSquare, occupied) & ~friendlyPieces & checkMask & movementMask;

                if (Bitboard.Contains(pinned, pieceSquare))
                    attacks &= pinLines[pieceSquare.Index];
                while (attacks != 0)
                {
                    Square targetSquare = Bitboard.PopLeastSignificantBit(ref attacks);
                    moves[count++] = new Move(pieceSquare, targetSquare);
                }
            }

            while (orthogonalSliders != 0)
            {
                Square pieceSquare = Bitboard.PopLeastSignificantBit(ref orthogonalSliders);
                ulong attacks = MagicBitboards.GetRookAttacks(pieceSquare, occupied) & ~friendlyPieces & checkMask & movementMask;
                if (Bitboard.Contains(pinned, pieceSquare))
                    attacks &= pinLines[pieceSquare.Index];
                while (attacks != 0)
                {
                    Square targetSquare = Bitboard.PopLeastSignificantBit(ref attacks);
                    moves[count++] = new Move(pieceSquare, targetSquare);
                }
            }
        }

        /// <summary>
        /// Returns a bitboard of all the squares the opponent attacks
        /// Used to make sure the king doesn't go into check
        /// </summary>
        public static ulong GetOpponentAttacks(Position position)
        {
            Color enemyColor = position.SideToMove == Color.White ? Color.Black : Color.White;
            Square kingSquare = Bitboard.GetLeastSignificantSquare(position.board.GetPieceBitboard(PieceType.King, position.SideToMove));
            // The reason we remove the king from the occupied bitboard, is to prevent cases where the king is checked by a sliding piece
            // And the engine think the square behind the king is safe, even tho its still atacked by the same piece.
            ulong occupiedWithoutKing = Bitboard.ClearBit(position.board.Occupied, kingSquare);

            ulong attacks = 0;

            // Pawns
            ulong[] pawnAttacks = enemyColor == Color.White ? MoveTables.WhitePawnAttacks : MoveTables.BlackPawnAttacks;
            ulong enemyPawns = position.board.GetPieceBitboard(PieceType.Pawn, enemyColor);
            while (enemyPawns != 0)
            {
                Square square = Bitboard.PopLeastSignificantBit(ref enemyPawns);
                attacks |= pawnAttacks[square.Index];
            }
            // Knights
            ulong knights = position.board.GetPieceBitboard(PieceType.Knight, enemyColor);
            while (knights != 0)
            {
                Square square = Bitboard.PopLeastSignificantBit(ref knights);
                attacks |= MoveTables.KnightAttacks[square.Index];
            }
            // Bishops + queens
            ulong diagonal = position.board.GetPieceBitboard(PieceType.Bishop, enemyColor)
                     | position.board.GetPieceBitboard(PieceType.Queen, enemyColor);
            while (diagonal != 0)
            {
                Square square = Bitboard.PopLeastSignificantBit(ref diagonal);
                attacks |= MagicBitboards.GetBishopAttacks(square, occupiedWithoutKing);
            }
            // Rooks + queens
            ulong orthogonal = position.board.GetPieceBitboard(PieceType.Rook, enemyColor)
                     | position.board.GetPieceBitboard(PieceType.Queen, enemyColor);
            while (orthogonal != 0)
            {
                Square square = Bitboard.PopLeastSignificantBit(ref orthogonal);
                attacks |= MagicBitboards.GetRookAttacks(square, occupiedWithoutKing);
            }

            // Enemy king
            Square enemyKingSquare = Bitboard.GetLeastSignificantSquare(position.board.GetPieceBitboard(PieceType.King, enemyColor));
            attacks |= MoveTables.KingAttacks[enemyKingSquare.Index];

            return attacks;
        }

        /// <summary>
        /// Return a ulong of all the enemy pieces which check our king
        /// If there are none, return an empty bitboard.
        /// </summary>
        public static ulong ComputeCheckers(Position position, Square kingSquare, Color enemyColor)
        {
            ulong occupied = position.board.Occupied;
            ulong attackerPawns = position.board.GetPieceBitboard(PieceType.Pawn, enemyColor);
            ulong attackerKnights = position.board.GetPieceBitboard(PieceType.Knight, enemyColor);
            ulong attackerDiagonalSilders = position.board.GetPieceBitboard(PieceType.Bishop, enemyColor)
                                  | position.board.GetPieceBitboard(PieceType.Queen, enemyColor);
            ulong attackerOrthogonalSliders = position.board.GetPieceBitboard(PieceType.Rook, enemyColor)
                                  | position.board.GetPieceBitboard(PieceType.Queen, enemyColor);

            ulong[] pawnAttacks = position.SideToMove == Color.White ? MoveTables.WhitePawnAttacks : MoveTables.BlackPawnAttacks;

            return (pawnAttacks[kingSquare.Index] & attackerPawns)
                  | (MoveTables.KnightAttacks[kingSquare.Index] & attackerKnights)
                  | (MagicBitboards.GetBishopAttacks(kingSquare, occupied) & attackerDiagonalSilders)
                  | (MagicBitboards.GetRookAttacks(kingSquare, occupied) & attackerOrthogonalSliders);
        }


        /// <summary>
        /// Computes all the pins in the position
        /// </summary>
        public static void ComputePins(Position position, Square kingSquare, Color enemyColor, out ulong pinned, Span<ulong> pinLines)
        {
            for (int i = 0; i < 64; i++) 
                pinLines[i] = ulong.MaxValue;

            pinned = 0;

            ulong friendlyPieces = position.SideToMove == Color.White ? position.board.WhiteOccupancy : position.board.BlackOccupancy;
            ulong occupiedSquares = position.board.Occupied;

            ulong enemyOrthogonals = position.board.GetPieceBitboard(PieceType.Rook, enemyColor)
                                  | position.board.GetPieceBitboard(PieceType.Queen, enemyColor);
            ulong enemyDiagonals = position.board.GetPieceBitboard(PieceType.Bishop, enemyColor)
                                  | position.board.GetPieceBitboard(PieceType.Queen, enemyColor);

            pinned |= ScanPinners(kingSquare, friendlyPieces, occupiedSquares, enemyOrthogonals, isBishop: false, pinLines);
            pinned |= ScanPinners(kingSquare, friendlyPieces, occupiedSquares, enemyDiagonals, isBishop: true, pinLines);
        }

        /// <summary>
        /// returns a bitboard of all the enemy sliders which pin our king, and fills the pinLines span with all the pinned squares
        /// </summary>
        static ulong ScanPinners(Square kingSquare, ulong friendlyPieces, ulong occupiedSquares, ulong enemySliders, bool isBishop, Span<ulong> pinLines)
        {
            ulong directAttacks = isBishop
                ? MagicBitboards.GetBishopAttacks(kingSquare, occupiedSquares) : MagicBitboards.GetRookAttacks(kingSquare, occupiedSquares);

            ulong friendlyBlockers = directAttacks & friendlyPieces;
            ulong throughOccupancy = occupiedSquares ^ friendlyBlockers;     // remove them

            ulong xrayAttacks = isBishop
                ? MagicBitboards.GetBishopAttacks(kingSquare, throughOccupancy) : MagicBitboards.GetRookAttacks(kingSquare, throughOccupancy);

            ulong xrayPinners = xrayAttacks & enemySliders & ~directAttacks;

            ulong pinned = 0;
            while (xrayPinners != 0)
            {
                Square pinnerSquare = Bitboard.PopLeastSignificantBit(ref xrayPinners);
                ulong between = Bitboard.GetSquaresBetween(kingSquare, pinnerSquare);
                ulong ourBlocker = between & friendlyPieces;
                // X-rays were constructed so exactly one of our pieces sits between king & pinner.
                if (ourBlocker != 0 && BitOperations.PopCount(ourBlocker) == 1)
                {
                    Square pinnedSquare = Bitboard.GetLeastSignificantSquare(ourBlocker);
                    pinned |= ourBlocker;
                    pinLines[pinnedSquare.Index] = between | Bitboard.Bit(pinnerSquare);
                }
            }
            return pinned;
        }

        /// <summary>
        /// Performs a recursive Perft test to count the number of
        /// move sequences available up to the specified depth.
        /// </summary>
        /// <returns>The total number of leaf nodes reached.</returns>
        public static ulong PerformPerftTest(Position position, int depth)
        {
            Span<Move> moves = stackalloc Move[256];
            Engine.GetLegalMoves(ref moves);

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
