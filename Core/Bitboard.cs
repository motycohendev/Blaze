using System.Numerics;

namespace Blaze.Core
{
    public static class Bitboard
    {
        public static ulong Set(Square square)
        {
            return 1UL << square.Index;
        }

        public static bool Contains(ulong bitboard, Square square)
        {
            return (bitboard & Set(square)) != 0;
        }

        public static ulong SetBit(ulong bitboard, Square square)
        {
            return bitboard | Set(square);
        }

        public static ulong ClearBit(ulong bitboard, Square square)
        {
            return bitboard & ~Set(square);
        }

        public static int Count(ulong bitboard)
        {
            return BitOperations.PopCount(bitboard);
        }

        public static Square GetLeastSignificantSquare(ulong bitboard)
        {
            if (bitboard == 0)
                throw new ArgumentException("Bitboard is empty.");

            return new Square(BitOperations.TrailingZeroCount(bitboard));
        }

        public static Square PopLeastSignificantBit(ref ulong bitboard)
        {
            Square square = GetLeastSignificantSquare(bitboard);

            bitboard &= bitboard - 1;

            return square;
        }
    }
}