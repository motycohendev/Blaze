using System.Numerics;

namespace Blaze.Core.MoveGen
{
    /// <summary>
    /// Generates sliding-piece attacks using magic bitboards.
    /// Attack tables are initialized once and reused throughout the game.
    /// </summary>
    public static class MagicBitboards
    {
        private readonly struct MagicEntry
        {
            public ulong Mask { get; }
            public ulong Magic { get; }
            public int Shift { get; }
            public ulong[] Attacks { get; }

            public MagicEntry(ulong mask, ulong magic)
            {
                Mask = mask;
                Magic = magic;

                int bits = BitOperations.PopCount(mask);
                Shift = 64 - bits;
                Attacks = new ulong[1 << bits];
            }
        }

        private static readonly MagicEntry[] RookEntries = new MagicEntry[64];
        private static readonly MagicEntry[] BishopEntries = new MagicEntry[64];

        // precomputed rook magic numbers.
        private static readonly ulong[] RookMagics =
        {
            0x8A80104000800020UL, 0x140002000100040UL,
            0x2801880A0017001UL, 0x100081001000420UL,
            0x200020010080420UL, 0x3001C0002010008UL,
            0x8480008002000100UL, 0x2080088004402900UL,
            0x800098204000UL, 0x2024401000200040UL,
            0x100802000801000UL, 0x120800800801000UL,
            0x208808088000400UL, 0x2802200800400UL,
            0x2200800100020080UL, 0x801000060821100UL,
            0x80044006422000UL, 0x100808020004000UL,
            0x12108A0010204200UL, 0x140848010000802UL,
            0x481828014002800UL, 0x8094004002004100UL,
            0x4010040010010802UL, 0x20008806104UL,
            0x100400080208000UL, 0x2040002120081000UL,
            0x21200680100081UL, 0x20100080080080UL,
            0x2000A00200410UL, 0x20080800400UL,
            0x80088400100102UL, 0x80004600042881UL,
            0x4040008040800020UL, 0x440003000200801UL,
            0x4200011004500UL, 0x188020010100100UL,
            0x14800401802800UL, 0x2080040080800200UL,
            0x124080204001001UL, 0x200046502000484UL,
            0x480400080088020UL, 0x1000422010034000UL,
            0x30200100110040UL, 0x100021010009UL,
            0x2002080100110004UL, 0x202008004008002UL,
            0x20020004010100UL, 0x2048440040820001UL,
            0x101002200408200UL, 0x40802000401080UL,
            0x4008142004410100UL, 0x2060820C0120200UL,
            0x1001004080100UL, 0x20C020080040080UL,
            0x2935610830022400UL, 0x44440041009200UL,
            0x280001040802101UL, 0x2100190040002085UL,
            0x80C0084100102001UL, 0x4024081001000421UL,
            0x20030A0244872UL, 0x12001008414402UL,
            0x2006104900A0804UL, 0x1004081002402UL
        };

        // precomputed bishop magic numbers.
        private static readonly ulong[] BishopMagics =
        {
            0x40040844404084UL, 0x2004208A004208UL,
            0x10190041080202UL, 0x108060845042010UL,
            0x581104180800210UL, 0x2112080446200010UL,
            0x1080820820060210UL, 0x3C0808410220200UL,
            0x4050404440404UL, 0x21001420088UL,
            0x24D0080801082102UL, 0x1020A0A020400UL,
            0x40308200402UL, 0x4011002100800UL,
            0x401484104104005UL, 0x801010402020200UL,
            0x400210C3880100UL, 0x404022024108200UL,
            0x810018200204102UL, 0x4002801A02003UL,
            0x85040820080400UL, 0x810102C808880400UL,
            0xE900410884800UL, 0x8002020480840102UL,
            0x220200865090201UL, 0x2010100A02021202UL,
            0x152048408022401UL, 0x20080002081110UL,
            0x4001001021004000UL, 0x800040400A011002UL,
            0xE4004081011002UL, 0x1C004001012080UL,
            0x8004200962A00220UL, 0x8422100208500202UL,
            0x2000402200300C08UL, 0x8646020080080080UL,
            0x80020A0200100808UL, 0x2010004880111000UL,
            0x623000A080011400UL, 0x42008C0340209202UL,
            0x209188240001000UL, 0x400408A884001800UL,
            0x110400A6080400UL, 0x1840060A44020800UL,
            0x90080104000041UL, 0x201011000808101UL,
            0x1A2208080504F080UL, 0x8012020600211212UL,
            0x500861011240000UL, 0x180806108200800UL,
            0x4000020E01040044UL, 0x300000261044000AUL,
            0x802241102020002UL, 0x20906061210001UL,
            0x5A84841004010310UL, 0x4010801011C04UL,
            0xA010109502200UL, 0x4A02012000UL,
            0x500201010098B028UL, 0x8040002811040900UL,
            0x28000010020204UL, 0x6000020202D0240UL,
            0x8918844842082200UL, 0x4010011029020020UL
        };

        static MagicBitboards()
        {
            InitializeRookAttacks();
            InitializeBishopAttacks();
        }

        /// <summary>
        /// Returns all rook attacks from the given square.
        /// </summary>
        public static ulong GetRookAttacks(Square square, ulong occupied)
        {
            MagicEntry entry = RookEntries[square.Index];

            ulong blockers = occupied & entry.Mask;
            int index = (int)((blockers * entry.Magic) >> entry.Shift);

            return entry.Attacks[index];
        }

        /// <summary>
        /// Returns all bishop attacks from the given square.
        /// </summary>
        public static ulong GetBishopAttacks(Square square, ulong occupied)
        {
            MagicEntry entry = BishopEntries[square.Index];

            ulong blockers = occupied & entry.Mask;
            int index = (int)((blockers * entry.Magic) >> entry.Shift);

            return entry.Attacks[index];
        }

        /// <summary>
        /// Returns all queen attacks from the given square.
        /// </summary>
        public static ulong GetQueenAttacks(Square square, ulong occupied)
        {
            return GetRookAttacks(square, occupied) | GetBishopAttacks(square, occupied);
        }

        private static void InitializeRookAttacks()
        {
            for (int square = 0; square < 64; square++)
            {
                ulong mask = GenerateRookMask(square);

                MagicEntry entry = new(mask, RookMagics[square]);

                InitializeAttackTable(square, ref entry, true);

                RookEntries[square] = entry;
            }
        }

        private static void InitializeBishopAttacks()
        {
            for (int square = 0; square < 64; square++)
            {
                ulong mask = GenerateBishopMask(square);

                MagicEntry entry = new(mask, BishopMagics[square]);

                InitializeAttackTable(square, ref entry, false);

                BishopEntries[square] = entry;
            }
        }

        /// <summary>
        /// Initializes the attack lookup table for a square.
        /// </summary>
        private static void InitializeAttackTable(int square, ref MagicEntry entry, bool isRook)
        {
            ulong occupancy = 0;

            do
            {
                int index = (int)(((occupancy & entry.Mask) * entry.Magic) >> entry.Shift);

                ulong attacks = isRook ? GenerateRookAttacks(square, occupancy) : GenerateBishopAttacks(square, occupancy);

                entry.Attacks[index] = attacks;

                occupancy = (occupancy - entry.Mask) & entry.Mask;

            } while (occupancy != 0);
        }

        /// <summary>
        /// Generates the relevant rook occupancy mask.
        /// Board-edge squares are excluded because they do not
        /// affect the magic index calculation.
        /// </summary>
        private static ulong GenerateRookMask(int square)
        {
            ulong mask = 0;

            int file = square % 8;
            int rank = square / 8;

            for (int r = rank + 1; r <= 6; r++)
                mask |= 1UL << (r * 8 + file);

            for (int r = rank - 1; r >= 1; r--)
                mask |= 1UL << (r * 8 + file);

            for (int f = file + 1; f <= 6; f++)
                mask |= 1UL << (rank * 8 + f);

            for (int f = file - 1; f >= 1; f--)
                mask |= 1UL << (rank * 8 + f);

            return mask;
        }

        /// <summary>
        /// Generates the relevant bishop occupancy mask.
        /// Board-edge squares are excluded because they do not
        /// affect the magic index calculation.
        /// </summary>
        private static ulong GenerateBishopMask(int square)
        {
            ulong mask = 0;

            int file = square % 8;
            int rank = square / 8;

            for (int f = file + 1, r = rank + 1; f <= 6 && r <= 6; f++, r++)
                mask |= 1UL << (r * 8 + f);

            for (int f = file - 1, r = rank + 1; f >= 1 && r <= 6; f--, r++)
                mask |= 1UL << (r * 8 + f);

            for (int f = file + 1, r = rank - 1; f <= 6 && r >= 1; f++, r--)
                mask |= 1UL << (r * 8 + f);

            for (int f = file - 1, r = rank - 1; f >= 1 && r >= 1; f--, r--)
                mask |= 1UL << (r * 8 + f);

            return mask;
        }

        /// <summary>
        /// Generates rook attacks by tracing the four orthogonal directions.
        /// Used only during initialization.
        /// </summary>
        private static ulong GenerateRookAttacks(int square, ulong occupied)
        {
            return GenerateSlidingAttacks(square, occupied, new int[] { 1, -1, 8, -8 }, true);
        }

        /// <summary>
        /// Generates bishop attacks by tracing the four diagonal directions.
        /// Used only during initialization.
        /// </summary>
        private static ulong GenerateBishopAttacks(int square, ulong occupied)
        {
            return GenerateSlidingAttacks(square, occupied, new int[] { 7, -7, 9, -9 }, false);
        }

        /// <summary>
        /// Traces sliding attacks in the specified directions.
        /// </summary>
        private static ulong GenerateSlidingAttacks(int square, ulong occupied, int[] directions, bool orthogonal)
        {
            ulong attacks = 0;

            int startFile = square % 8;
            int startRank = square / 8;

            foreach (int direction in directions)
            {
                int targetSquare = square;

                while (true)
                {
                    int previousFile = targetSquare % 8;

                    targetSquare += direction;

                    if ((uint)targetSquare >= 64)
                        break;

                    int targetFile = targetSquare % 8;
                    int targetRank = targetSquare / 8;

                    // Prevent wrapping around the board edges.
                    if (Math.Abs(targetFile - previousFile) !=
                        (orthogonal && Math.Abs(direction) == 8 ? 0 : 1))
                    {
                        break;
                    }

                    attacks |= 1UL << targetSquare;

                    // Include the blocking square, then stop.
                    if ((occupied & (1UL << targetSquare)) != 0)
                        break;
                }
            }

            return attacks;
        }
    }
}