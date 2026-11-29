namespace Blaze.Core
{
    public class Board
    {
        private readonly ulong[] pieceBitboards = new ulong[12];

        public ulong WhiteOccupancy => GetOccupancy(Color.White);

        public ulong BlackOccupancy => GetOccupancy(Color.Black);

        public ulong Occupied => WhiteOccupancy | BlackOccupancy;

        /// <summary>
        /// Returns the bitboard belonging to a specific piece and color.
        /// </summary>
        public ulong GetPieceBitboard(PieceType type, Color color)
        {
            return pieceBitboards[GetIndex(type, color)];
        }

        /// <summary>
        /// Returns all occupied squares belonging to a color.
        /// </summary>
        public ulong GetOccupancy(Color color)
        {
            ulong occupancy = 0;

            for (int type = 0; type < 6; type++)
            {
                occupancy |= pieceBitboards[(int)color * 6 + type];
            }

            return occupancy;
        }

        /// <summary>
        /// Returns the piece occupying a square, or Piece.None.
        /// </summary>
        public Piece GetPieceAt(Square square)
        {
            ulong squareBit = Bitboard.Set(square);

            for (int i = 0; i < pieceBitboards.Length; i++)
            {
                if ((pieceBitboards[i] & squareBit) != 0)
                {
                    Color color = (Color)(i / 6);
                    PieceType type = (PieceType)(i % 6 + 1);

                    return new Piece(type, color);
                }
            }

            return Piece.None;
        }

        /// <summary>
        /// Places a piece on the board.
        /// </summary>
        public void AddPiece(Piece piece, Square square)
        {
            if (piece.IsNone)
                throw new ArgumentException("Cannot add an empty piece.");

            if ((Occupied & Bitboard.Set(square)) != 0)
                throw new InvalidOperationException("Square is already occupied.");

            int index = GetIndex(piece.Type, piece.Color);

            pieceBitboards[index] |= Bitboard.Set(square);
        }

        /// <summary>
        /// Removes a piece from the board.
        /// </summary>
        public void RemovePiece(Piece piece, Square square)
        {
            if (piece.IsNone)
                throw new ArgumentException("Cannot remove an empty piece.");

            int index = GetIndex(piece.Type, piece.Color);
            ulong squareBit = Bitboard.Set(square);

            if ((pieceBitboards[index] & squareBit) == 0)
                throw new InvalidOperationException("Piece does not exist on that square.");

            pieceBitboards[index] &= ~squareBit;
        }

        /// <summary>
        /// Clears all pieces from the board.
        /// </summary>
        public void Clear()
        {
            Array.Clear(pieceBitboards);
        }

        private static int GetIndex(PieceType type, Color color)
        {
            if (type < PieceType.Pawn || type > PieceType.King)
                throw new ArgumentOutOfRangeException(nameof(type));

            if (color != Color.White && color != Color.Black)
                throw new ArgumentOutOfRangeException(nameof(color));

            return (int)color * 6 + (int)type - 1;
        }
    }
}