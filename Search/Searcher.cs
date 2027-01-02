using Blaze.Core;
using Blaze.Core.MoveGen;
using Blaze.Evaluation;
using System.Diagnostics;

namespace Blaze.Search
{
    public static class Searcher
    {

        private const int NEGATIVE_INFINITY = -1_000_000;
        private static Move bestMove;
        private static int nodesSearched = 0;
        private static Stopwatch stopwatch = new Stopwatch();

        public static Move StartNewSearch(Position position)
        {
            bestMove = Move.None;

            nodesSearched = 0;
            stopwatch.Restart();

            int eval = Search(position, 3, 0);

            PrintInfoLine(3, eval, nodesSearched, stopwatch.Elapsed);

            return bestMove;
        }

        private static int Search(Position position, int depth, int plyFromRoot)
        {
            if (depth == 0)
            {
                return Evaluator.Evaluate(position);
            }

            Span<Move> moves = stackalloc Move[256];
            int count = Engine.GetLegalMoves(ref moves);
            if (count == 0)
            {
                if (MoveGenerator.IsInCheck())
                {
                    return NEGATIVE_INFINITY + plyFromRoot;
                }
                return 0;
            }
            if (position.isDraw())
            {
                return 0;
            }

            int bestScore = NEGATIVE_INFINITY;
            for (int i = 0; i < count; i++)
            {
                nodesSearched += 1;
                position.MakeMove(moves[i]);
                int score = -Search(position, depth - 1, plyFromRoot + 1);
                position.UndoMove(moves[i]);

                if (score > bestScore)
                {
                    bestScore = score;

                    if (plyFromRoot == 0)
                    {
                        bestMove = moves[i];
                    }
                }
            }

            return bestScore;
        }

        private static void PrintInfoLine(int depth, int score, int nodes, TimeSpan elapsed)
        {
            int nps = (int) (nodes / elapsed.TotalSeconds);
            Console.WriteLine($"info depth {depth} score cp {score} nodes {nodes} time {elapsed.Milliseconds} nps {nps} pv {bestMove}");
        }
    }
}