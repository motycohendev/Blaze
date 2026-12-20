namespace Blaze.Core
{
    /// <summary>
    /// Represents a chessboard square using a zero-based index (0-63),
    /// starting from a1 (0) and ending at h8 (63).
    /// </summary>
    public readonly struct Square
    {
        public int Index { get; }

        public int File => Index % 8;
        public int Rank => Index / 8;

        public bool IsNone => Index == -1;

        /// <summary>
        /// Represents an empty square.
        /// </summary>
        public static Square None => new(-1, true);

        public Square(int index)
        {
            if ((uint)index >= 64)
                throw new ArgumentOutOfRangeException(nameof(index));

            Index = index;
        }

        //Special constructor for the None square, which has an index of -1
        private Square(int index, bool isNone)
        {
            if (isNone && index != -1 || !isNone && (uint)index >= 64)
                throw new ArgumentOutOfRangeException(nameof(index));
            Index = index;
        }

        /// <summary>
        /// Returns the square in algebraic notation (e.g. "e4").
        /// </summary>
        public override string ToString()
        {
            return $"{(char)('a' + File)}{Rank + 1}";
        }

        /// <summary>
        /// Attempts to parse a square from algebraic notation.
        /// </summary>
        public static bool TryParse(string? value, out Square square)
        {
            square = default;

            if (value == null || value.Length != 2)
                return false;

            char file = value[0];
            char rank = value[1];

            if (file < 'a' || file > 'h' || rank < '1' || rank > '8')
                return false;

            square = new Square((rank - '1') * 8 + (file - 'a'));

            return true;
        }
    }
}