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
            GenerateKnightMoves(position, moves, ref count);

            // Resize the array to contain only the generated moves.
            Array.Resize(ref moves, count);

            return moves;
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
