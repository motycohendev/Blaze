using Blaze.Core;
using Blaze.Core.MoveGen;
using Blaze.Evaluation;
using System.Diagnostics;

namespace Blaze.Search
{
    public static class Searcher
    {
        public const int NEGATIVE_INFINITY = -1_000_000;
        public const int MAX_DEPTH = 256;

        public static int CurrentDepth;
        private static Move bestMove;
        private static int nodesSearched;
        private static readonly Stopwatch stopwatch = new();

        private static int thinkingTimeMs;
        private static bool shouldStop;

        private static readonly Move[,] pvTable = new Move[MAX_DEPTH + 1, MAX_DEPTH + 1];

        private static readonly int[] pvLength = new int[MAX_DEPTH + 1];

        public static Move StartNewSearch(Position position, int timeMs)
        {
            bestMove = Move.None;
            nodesSearched = 0;
            thinkingTimeMs = timeMs;
            shouldStop = false;

            Array.Clear(pvTable);
            Array.Clear(pvLength);

            stopwatch.Restart();

            StartIterativeDeepeningSearch(position);

            stopwatch.Stop();

            return bestMove;
        }

        private static void StartIterativeDeepeningSearch(Position position)
        {
            for (CurrentDepth = 1; CurrentDepth <= MAX_DEPTH; CurrentDepth++)
            {
                Move iterationBestMove = bestMove;

                int eval = Search(position, CurrentDepth, NEGATIVE_INFINITY, -NEGATIVE_INFINITY, 0, ref iterationBestMove);

                // Discard incomplete iterations.
                if (shouldStop && CurrentDepth > 1)
                    break;

                bestMove = iterationBestMove;

                PrintInfoLine(CurrentDepth, eval, nodesSearched, stopwatch.Elapsed);
            }
        }

        private static int Search(Position position, int depth, int alpha, int beta, int plyFromRoot, ref Move rootBestMove)
        {
            pvLength[plyFromRoot] = plyFromRoot;

            if (ShouldStopSearch())
                return 0;

            if (depth == 0)
                return QuiescenceSearch(position, alpha, beta);

            Span<Move> moves = stackalloc Move[256];

            int count = MoveGenerator.GenerateLegalMoves(position, ref moves);

            if (count == 0)
            {
                if (MoveGenerator.IsInCheck())
                    return NEGATIVE_INFINITY + plyFromRoot;

                return 0;
            }

            if (position.isDraw())
                return 0;

            int bestScore = NEGATIVE_INFINITY;

            for (int i = 0; i < count; i++)
            {
                nodesSearched++;

                position.MakeMove(moves[i]);

                int score = -Search(position, depth - 1, -beta, -alpha, plyFromRoot + 1, ref rootBestMove);

                position.UndoMove(moves[i]);

                if (shouldStop)
                    return 0;

                if (score > bestScore)
                {
                    bestScore = score;

                    // Update principal variation.
                    pvTable[plyFromRoot, plyFromRoot] = moves[i];

                    for (int j = plyFromRoot + 1; j < pvLength[plyFromRoot + 1]; j++)
                    {
                        pvTable[plyFromRoot, j] = pvTable[plyFromRoot + 1, j];
                    }

                    pvLength[plyFromRoot] = pvLength[plyFromRoot + 1];

                    if (plyFromRoot == 0)
                        rootBestMove = moves[i];
                }
                alpha = Math.Max(alpha, bestScore);
                if (alpha >= beta)
                    break; // Beta cutoff
            }

            return bestScore;
        }

        private static int QuiescenceSearch(Position position, int alpha, int beta)
        {
            if (ShouldStopSearch())
                return 0;

            int standPat = Evaluator.Evaluate(position);

            if (standPat >= beta)
                return standPat;

            if (standPat > alpha)
                alpha = standPat;

            Span<Move> moves = stackalloc Move[256];
            int count = MoveGenerator.GenerateLegalMoves(position, ref moves, generateCapturesOnly: true);

            for (int i = 0; i < count; i++)
            {
                nodesSearched++;

                position.MakeMove(moves[i]);

                int score = -QuiescenceSearch(position, -beta, -alpha);

                position.UndoMove(moves[i]);

                if (shouldStop)
                    return 0;

                if (score >= beta)
                    return score;
                if (score > standPat)
                    standPat = score;
                if (score > alpha)
                    alpha = score;
            }

            return standPat;
        }

        private static bool ShouldStopSearch()
        {
            if (stopwatch.ElapsedMilliseconds < thinkingTimeMs)
                return false;

            shouldStop = true;
            return true;
        }

        private static void PrintInfoLine(int depth, int score, int nodes, TimeSpan elapsed)
        {
            double seconds = elapsed.TotalSeconds;

            int nps = seconds > 0 ? (int)(nodes / seconds) : 0;

            string pv = "";

            for (int i = 0; i < pvLength[0]; i++)
            {
                pv += pvTable[0, i] + " ";
            }

            Console.WriteLine(
                $"info depth {depth} score cp {score} " +
                $"nodes {nodes} time {elapsed.TotalMilliseconds:F0} " +
                $"nps {nps} pv {pv.TrimEnd()}");
        }
    }
}
