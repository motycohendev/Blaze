namespace Blaze.Core
{
    /// <summary>
    /// Represents a chessboard using twelve piece bitboards.
    /// </summary>
    public class Board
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
        /// Removes the given piece from the specified square, and removes the square from the piece's bitboard.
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
        /// Moves a piece to a square
        /// </summary>
        public void MovePiece(Square startingSquare, Square targetSquare)
        {
            Piece piece = GetPieceAt(startingSquare);
            RemovePiece(piece, startingSquare);
            AddPiece(piece, targetSquare);

            MovePieceBitboard(piece, startingSquare, targetSquare);
        }

        /// <summary>
        /// Moves a piece from one square to another within its bitboard.
        /// </summary>
        public void MovePieceBitboard(Piece piece, Square startingSquare, Square targetSquare)
        {
            int index = Piece.GetIndex(piece);

            ulong startingBit = 1UL << startingSquare.Index;
            ulong targetBit = 1UL << targetSquare.Index;

            pieceBitboards[index] &= ~startingBit;
            pieceBitboards[index] |= targetBit;
        }

        /// <summary>
        /// Toggles off a square in a given piece's bitboard
        /// </summary>
        public void RemoveSquareFromPieceBitboard(Piece piece, Square square)
        {
            int index = Piece.GetIndex(piece);
            ulong squareBit = 1UL << square.Index;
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