
namespace Blaze.Core
{
    /// <summary>
    /// Provides Zobrist hashing for chess positions.
    /// </summary>
    public static class Zobrist
    {
        private static readonly ulong[,] PieceKeys = new ulong[12, 64];
        private static readonly ulong[] CastlingKeys = new ulong[16];
        private static readonly ulong[] EnPassantKeys = new ulong[8];

        private static readonly ulong SideToMoveKey;

        static Zobrist()
        {
            Random random = new(123456789);

            for (int piece = 0; piece < 12; piece++)
            {
                for (int square = 0; square < 64; square++)
                {
                    PieceKeys[piece, square] = RandomUlong(random);
                }
            }

            for (int i = 0; i < 16; i++)
            {
                CastlingKeys[i] = RandomUlong(random);
            }

            for (int i = 0; i < 8; i++)
            {
                EnPassantKeys[i] = RandomUlong(random);
            }

            SideToMoveKey = RandomUlong(random);
        }

        private static ulong RandomUlong(Random random)
        {
            byte[] bytes = new byte[8];
            random.NextBytes(bytes);
            return BitConverter.ToUInt64(bytes);
        }

        public static ulong CalculateHash(Position position)
        {
            ulong hash = 0;

            for (int color = 0; color < 2; color++)
            {
                for (int type = 1; type <= 6; type++)
                {
                    Piece piece = new((PieceType)type, (Color)color);

                    ulong bitboard = position.board.GetPieceBitboard(piece);

                    while (bitboard != 0)
                    {
                        Square square = Bitboard.PopLeastSignificantBit(ref bitboard);

                        hash ^= PieceKeys[
                            Piece.GetIndex(piece),
                            square.Index    
                        ];
                    }
                }
            }

            if (position.SideToMove == Color.Black)
                hash ^= SideToMoveKey;

            hash ^= CastlingKeys[(int)position.CastlingRights];

            if (position.EnPassantSquare != Square.None)
            {
                hash ^= EnPassantKeys[position.EnPassantSquare.File];
            }

            return hash;
        }
    }
}
