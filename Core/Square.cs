
namespace Blaze.Core
{
    /// <summary>
    /// Represents a chessboard square using a zero-based index (0-63),
    /// starting from a1 (0) and ending at h8 (63).
    /// </summary>
    public readonly struct Square : IEquatable<Square>
    {
        public int Index { get; }

        public int File => Index % 8;
        public int Rank => Index / 8;

        public bool IsNone => Index == -1;

        /// <summary>
        /// Represents an invalid or undefined square.
        /// </summary>
        public static Square None => new(-1, true);

        public Square(int index)
        {
            if ((uint)index >= 64)
                throw new ArgumentOutOfRangeException(nameof(index));

            Index = index;
        }

        public Square(int rank, int file)
        {
            if ((uint)rank >= 8)
                throw new ArgumentOutOfRangeException(nameof(rank));
            if ((uint)file >= 8)
                throw new ArgumentOutOfRangeException(nameof(file));
            Index = rank * 8 + file;
        }

        /// <summary>
        /// Creates the special None square.
        /// </summary>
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
            if (IsNone)
                return "-";

            return $"{(char)('a' + File)}{Rank + 1}";
        }

        /// <summary>
        /// Attempts to parse a square from algebraic notation.
        /// </summary>
        public static bool TryParse(string? value, out Square square)
        {
            square = None;

            if (value == null || value.Length != 2)
                return false;

            char file = value[0];
            char rank = value[1];

            if (file < 'a' || file > 'h' || rank < '1' || rank > '8')
                return false;

            square = new Square((rank - '1') * 8 + (file - 'a'));

            return true;
        }

        public bool Equals(Square other)
        {
            return Index == other.Index;
        }

        public override bool Equals(object? obj)
        {
            return obj is Square other && Equals(other);
        }

        public override int GetHashCode()
        {
            return Index;
        }

        public static bool operator ==(Square left, Square right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(Square left, Square right)
        {
            return !left.Equals(right);
        }
    }
}
