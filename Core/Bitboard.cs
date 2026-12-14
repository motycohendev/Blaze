using System.Numerics;

namespace Blaze.Core
{
    /// <summary>
    /// Provides utility methods for manipulating bitboards.
    /// </summary>
    public static class Bitboard
    {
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
    }
}