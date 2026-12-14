namespace Blaze.Core
{
    /// <summary>
    /// Represents a chessboard using twelve piece bitboards.
    /// </summary>
    public sealed class Board
    {
        private readonly ulong[] pieceBitboards = new ulong[12];

        public ulong WhiteOccupancy => GetOccupancy(Color.White);

        public ulong BlackOccupancy => GetOccupancy(Color.Black);

        public ulong Occupied => WhiteOccupancy | BlackOccupancy;

        public ulong GetPieceBitboard(Piece piece)
        {
            return pieceBitboards[Piece.GetIndex(piece.Type, piece.Color)];
        }

        public ulong GetPieceBitboard(PieceType type, Color color)
        {
            return pieceBitboards[Piece.GetIndex(type, color)];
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
        /// Returns the piece occupying a square, or Piece.None if it is empty.
        /// </summary>
        public Piece GetPieceAt(Square square)
        {
            for (int i = 0; i < pieceBitboards.Length; i++)
            {
                if (Bitboard.Contains(pieceBitboards[i], square))
                {
                    Color color = (Color)(i / 6);
                    PieceType type = (PieceType)(i % 6 + 1);

                    return new Piece(type, color);
                }
            }

            return Piece.None;
        }

        /// <summary>
        /// Places a piece on an unoccupied square.
        /// </summary>
        public void AddPiece(Piece piece, Square square)
        {
            if (piece.IsNone)
                throw new ArgumentException("Cannot add an empty piece.");

            if (Bitboard.Contains(Occupied, square))
                throw new InvalidOperationException("Square is already occupied.");

            int index = Piece.GetIndex(piece);

            pieceBitboards[index] |= Bitboard.Bit(square);
        }

        /// <summary>
        /// Removes a piece from the specified square.
        /// </summary>
        public void RemovePiece(Piece piece, Square square)
        {
            if (piece.IsNone)
                throw new ArgumentException("Cannot remove an empty piece.");

            int index = Piece.GetIndex(piece);
            ulong squareBit = Bitboard.Bit(square);

            if (!Bitboard.Contains(pieceBitboards[index], square))
                throw new InvalidOperationException("Piece does not exist on that square.");

            pieceBitboards[index] &= ~squareBit;
        }

        /// <summary>
        /// Removes all pieces from the board.
        /// </summary>
        public void Clear()
        {
            Array.Clear(pieceBitboards);
        }
    }
}