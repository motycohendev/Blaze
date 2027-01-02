using Blaze.Core;
using System.Numerics;

namespace Blaze.Evaluation
{
    public static class Evaluator
    {
        private static readonly int[] pieceValues =  
        {
            100,
            310,
            330,
            500,
            900,
            0
        };

        public static int Evaluate(Position position)
        {
            int colorBias = (position.SideToMove == Color.White) ? 1 : -1;

            int evaluation = EvaluateMaterial(position);
            evaluation += Activity.EvaluatePieceSquareTables(position);
            return evaluation * colorBias;
        }

        private static int EvaluateMaterial(Position position)
        {
            int material = 0;

            for (int i = 0; i < 12; i++)
            {
                int pieceCount = BitOperations.PopCount(position.board.pieceBitboards[i]);
                int colorFactor = (i < 6) ? 1 : -1; // White pieces are positive, black pieces are negative
                material += pieceCount * pieceValues[i % 6] * colorFactor;
            }

            return material;
        }
    }
}