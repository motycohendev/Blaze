
namespace Blaze.Core.MoveGen
{
    /// <summary>
    /// Stores precomputed attack tables used during move generation.
    /// These tables are initialized once and reused throughout the game.
    /// </summary>
    public static class MoveTables
    {
        /// <summary>
        /// Contains the attack bitboard for a knight on each square.
        /// Index 0 represents a1 and index 63 represents h8.
        /// </summary>
        public static readonly ulong[] KnightAttacks = new ulong[64];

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

        // Initialize all precomputed attack tables once.
        static MoveTables()
        {
            InitializeKnightAttacks();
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
    }
}
