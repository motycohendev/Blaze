
namespace Blaze.Core.MoveGen
{
    /// <summary>
    /// Stores precomputed attack tables used during move generation.
    /// These tables are initialized once and reused throughout the game.
    /// </summary>
    public static class MoveTables
    {
        // Contains the attack bitboard for a each piece on each square.
        // Index 0 represents a1 and index 63 represents h8.
        public static readonly ulong[] WhitePawnAttacks = new ulong[64];
        public static readonly ulong[] BlackPawnAttacks = new ulong[64];
        public static readonly ulong[] KnightAttacks = new ulong[64];
        public static readonly ulong[] KingAttacks = new ulong[64];

        // Possible pawn attack offsets (file, rank) for white and black.
        private static readonly (int File, int Rank)[] PawnOffsets =
        {
            ( -1,  1), // White pawn capture left
            (  1,  1), // White pawn capture right
            ( -1, -1), // Black pawn capture left
            (  1, -1)  // Black pawn capture right
        };

        // Possible knight movement offsets (file, rank).
        private static readonly (int File, int Rank)[] KnightOffsets =
        {
            ( 1,  2),
            ( 2,  1),
            ( 2, -1),
            ( 1, -2),
            (-1, -2),
            (-2, -1),
            (-2,  1),
            (-1,  2)
        };

        // Possible king movement offsets (file, rank).
        private static readonly (int File, int Rank)[] KingOffsets =
        {
            ( 1,  1),
            ( 1,  0),
            ( 1, -1),
            ( 0, -1),
            (-1, -1),
            (-1,  0),
            (-1,  1),
            ( 0,  1)
        };

        // Initialize all precomputed attack tables once.
        static MoveTables()
        {
            InitializePawnAttacks();
            InitializeKnightAttacks();
            InitializeKingAttacks();
        }

        /// <summary>
        /// Calculates the possible pawn captures from every square.
        /// Each result is stored as a bitboard, where set bits represent
        /// squares the pawn can capture.
        /// </summary>
        private static void InitializePawnAttacks()
        {
            for (int square = 0; square < 64; square++)
            {
                int file = square % 8;
                int rank = square / 8;
                ulong whiteAttacks = 0;
                ulong blackAttacks = 0;
                foreach (var (fileOffset, rankOffset) in PawnOffsets)
                {
                    int targetFile = file + fileOffset;
                    int targetRank = rank + rankOffset;
                    // Ignore destinations outside the board.
                    if ((uint)targetFile >= 8 || (uint)targetRank >= 8)
                        continue;
                    int targetSquare = targetRank * 8 + targetFile;
                    // Add the destination square to the appropriate attack bitboard.
                    if (rankOffset > 0)
                        whiteAttacks |= 1UL << targetSquare;
                    else
                        blackAttacks |= 1UL << targetSquare;
                }
                WhitePawnAttacks[square] = whiteAttacks;
                BlackPawnAttacks[square] = blackAttacks;
            }
        }

        /// <summary>
        /// Calculates the possible knight attacks from every square.
        /// Each result is stored as a bitboard, where set bits represent
        /// squares the knight can attack.
        /// </summary>
        private static void InitializeKnightAttacks()
        {
            for (int square = 0; square < 64; square++)
            {
                int file = square % 8;
                int rank = square / 8;

                ulong attacks = 0;

                foreach (var (fileOffset, rankOffset) in KnightOffsets)
                {
                    int targetFile = file + fileOffset;
                    int targetRank = rank + rankOffset;

                    // Ignore destinations outside the board.
                    if ((uint)targetFile >= 8 || (uint)targetRank >= 8)
                        continue;

                    int targetSquare = targetRank * 8 + targetFile;

                    // Add the destination square to the attack bitboard.
                    attacks |= 1UL << targetSquare;
                }

                KnightAttacks[square] = attacks;
            }
        }

        /// <summary>
        /// Calculates the possible king attacks from every square.
        /// Each result is stored as a bitboard, where set bits represent
        /// squares the king can attack.
        /// Does not consider castling moves, or checks.
        /// </summary>
        private static void InitializeKingAttacks()
        {
            for (int square = 0; square < 64; square++)
            {
                int file = square % 8;
                int rank = square / 8;

                ulong attacks = 0;

                foreach (var (fileOffset, rankOffset) in KingOffsets)
                {
                    int targetFile = file + fileOffset;
                    int targetRank = rank + rankOffset;

                    // Ignore destinations outside the board.
                    if ((uint)targetFile >= 8 || (uint)targetRank >= 8)
                        continue;

                    int targetSquare = targetRank * 8 + targetFile;

                    // Add the destination square to the attack bitboard.
                    attacks |= 1UL << targetSquare;
                }

                KingAttacks[square] = attacks;
            }
        }
    }
}
