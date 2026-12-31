using System.Numerics;

namespace Blaze.Core
{
    /// <summary>
    /// Provides utility methods for manipulating bitboards.
    /// </summary>
    public static class Bitboard
    {
        #region Masks
        public const ulong Rank1 = 0x00000000000000FFUL;
        public const ulong Rank2 = 0x000000000000FF00UL;
        public const ulong Rank3 = 0x0000000000FF0000UL;
        public const ulong Rank4 = 0x00000000FF000000UL;
        public const ulong Rank5 = 0x000000FF00000000UL;
        public const ulong Rank6 = 0x0000FF0000000000UL;
        public const ulong Rank7 = 0x00FF000000000000UL;
        public const ulong Rank8 = 0xFF00000000000000UL;


        public const ulong FileA = 0x0101010101010101UL;
        public const ulong FileB = 0x0202020202020202UL;
        public const ulong FileC = 0x0404040404040404UL;
        public const ulong FileD = 0x0808080808080808UL;
        public const ulong FileE = 0x1010101010101010UL;
        public const ulong FileF = 0x2020202020202020UL;
        public const ulong FileG = 0x4040404040404040UL;
        public const ulong FileH = 0x8080808080808080UL;
        #endregion


        /// <summary>
        /// Returns a bitboard containing only the specified square.
        /// </summary>
        public static ulong Bit(Square square)
        {
            return 1UL << square.Index;
        }

        /// <summary>
        /// Checks whether the specified square is occupied.
        /// </summary>
        public static bool Contains(ulong bitboard, Square square)
        {
            return (bitboard & Bit(square)) != 0;
        }

        /// <summary>
        /// Sets the bit corresponding to the specified square.
        /// </summary>
        public static ulong SetBit(ulong bitboard, Square square)
        {
            return bitboard | Bit(square);
        }

        /// <summary>
        /// Clears the bit corresponding to the specified square.
        /// </summary>
        public static ulong ClearBit(ulong bitboard, Square square)
        {
            return bitboard & ~Bit(square);
        }

        /// <summary>
        /// Returns the number of set bits in the bitboard.
        /// </summary>
        public static int Count(ulong bitboard)
        {
            return BitOperations.PopCount(bitboard);
        }

        /// <summary>
        /// Returns the square corresponding to the least significant set bit.
        /// </summary>
        public static Square GetLeastSignificantSquare(ulong bitboard)
        {
            if (bitboard == 0)
                throw new ArgumentException("Bitboard is empty.");

            return new Square(BitOperations.TrailingZeroCount(bitboard));
        }

        /// <summary>
        /// Removes and returns the square corresponding to the least significant set bit.
        /// </summary>
        public static Square PopLeastSignificantBit(ref ulong bitboard)
        {
            Square square = GetLeastSignificantSquare(bitboard);

            bitboard &= bitboard - 1;

            return square;
        }

        /// <summary>
        /// Gets all squares strictly between two squares on the same rank, file or diagonal.
        /// Returns 0 if the squares are not aligned.
        /// </summary>
        public static ulong GetSquaresBetween(Square startSquare, Square targetSquare)
        {
            int fileDifference = targetSquare.File - startSquare.File;
            int rankDifference = targetSquare.Rank - startSquare.Rank;

            // Determine the direction of movement.
            int fileDirection = Math.Sign(fileDifference);
            int rankDirection = Math.Sign(rankDifference);

            // Check whether the squares are aligned like a rook or bishop.
            bool sameRank = rankDifference == 0;
            bool sameFile = fileDifference == 0;
            bool sameDiagonal = Math.Abs(fileDifference) == Math.Abs(rankDifference);

            if (!sameRank && !sameFile && !sameDiagonal)
                return 0;

            ulong squares = 0;

            int file = startSquare.File + fileDirection;
            int rank = startSquare.Rank + rankDirection;

            // Add every square until reaching the target square.
            while (file != targetSquare.File || rank != targetSquare.Rank)
            {
                int squareIndex = rank * 8 + file;
                squares |= 1UL << squareIndex;

                file += fileDirection;
                rank += rankDirection;
            }

            return squares;
        }
    }
}