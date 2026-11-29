namespace Blaze.Core
{
    public readonly struct Square
    {
        public int Index { get; }

        public int File => Index % 8;
        public int Rank => Index / 8;

        public Square(int index)
        {
            if ((uint)index >= 64)
                throw new ArgumentOutOfRangeException(nameof(index));

            Index = index;
        }

        public override string ToString()
        {
            return $"{(char)('a' + File)}{Rank + 1}";
        }

        public static bool TryParse(string? value, out Square square)
        {
            square = default;

            if (value == null || value.Length != 2)
                return false;

            char file = value[0];
            char rank = value[1];

            if (file < 'a' || file > 'h' ||
                rank < '1' || rank > '8')
                return false;

            square = new Square(
                (rank - '1') * 8 + (file - 'a'));

            return true;
        }
    }
}