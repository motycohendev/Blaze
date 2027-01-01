using Blaze.Core.MoveGen;
using Blaze.Notation;
using System.Diagnostics;

namespace Blaze.UCI
{
    /// <summary>
    /// UCI (Universal Chess Interface) is a communication protocol
    /// between chess engines and graphical user interfaces (GUIs).
    /// It allows GUIs to communicate with engines using standardized commands.
    /// </summary>
    public static class UCI
    {
        /// <summary>
        /// Processes a UCI command received from the GUI.
        /// </summary>
        /// <returns>
        /// True if the engine should terminate; otherwise, false.
        /// </returns>
        public static bool ProcessCommand(string? command)
        {
            if (string.IsNullOrWhiteSpace(command))
            {
                return false;
            }

            string[] tokens = command.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);

            switch (tokens[0])
            {
                case "uci":
                    Console.WriteLine("id name Blaze");
                    Console.WriteLine("id author ItsExtraDev_");
                    Console.WriteLine("uciok");
                    break;

                case "isready":
                    Console.WriteLine("readyok");
                    break;

                case "ucinewgame":
                    break;

                case "position":
                    HandlePosition(tokens);
                    break;

                case "go":
                    HandleGo(tokens);
                    break;

                case "stop":
                    break;

                case "quit":
                    return true;


                case "d":
                    Engine.DisplayPosition();
                    break;

                default:
                    Console.WriteLine($"Unknown command: {command}");
                    break;
            }

            return false;
        }

        /// <summary>
        /// Selects a random legal move and sends it to the console in UCI bestmove format.
        /// </summary>
        private static void HandleGo(string[] tokens)
        {
            // Perform a perft test, no need to select a move so return after the test is complete.
            if (tokens.Length > 1 && tokens[1] == "perft")
            {
                PerformPerftTest(tokens);
                return;
            }

            // Currently just a place holder, play a random legal move.
            Span<Move> moves = stackalloc Move[256];
            Random random = new();
            Engine.GetLegalMoves(ref moves);
            string bestMove = moves[random.Next(0, moves.Length)].ToString();
            Console.WriteLine($"bestmove {bestMove}");
        }


        /// <summary>
        /// Runs a Perft test at the specified depth and displays the node count
        /// for each legal move, along with the total nodes, execution time,
        /// and nodes per second.
        /// </summary>
        private static void PerformPerftTest(string[] tokens)
        {
            // Validate the command arguments and make sure the depth is positive.
            if (tokens.Length < 3 || !int.TryParse(tokens[2], out int depth) || depth < 1)
            {
                throw new FormatException("Invalid depth for perft test.");
            }

            Stopwatch timer = Stopwatch.StartNew();
            ulong totalNodes = 0;

            // Generate all legal moves from the current position.
            Span<Move> moves = stackalloc Move[256];
            Engine.GetLegalMoves(ref moves);
            foreach (Move move in moves)
            {
                // Play the move, and recursively perform the Perft test at depth - 1.
                Engine.MakeMove(move);
                ulong nodes = depth == 1 ? 1 :MoveGenerator.PerformPerftTest(Engine.CurrentPosition, depth - 1);
                Engine.UndoMove(move);

                totalNodes += nodes;
                Console.WriteLine($"{move}: {nodes} nodes");
            }

            timer.Stop();

            double elapsedSeconds = timer.Elapsed.TotalSeconds;
            // ensure we don't divide by zero in case the elapsed time is extremely small.
            ulong nodesPerSecond = elapsedSeconds > 0 ? (ulong)(totalNodes / elapsedSeconds) : 0;

            Console.WriteLine();
            Console.WriteLine($"Total nodes: {totalNodes}");
            Console.WriteLine($"Time: {timer.Elapsed.TotalMilliseconds:F2} ms");
            Console.WriteLine($"Nodes per second: {nodesPerSecond:N0}");
        }


        /// <summary>
        /// Handles UCI position command and updates the engine's current position.
        /// </summary>
        private static void HandlePosition(string[] tokens)
        {
            if (tokens.Length < 2)
                throw new FormatException("Missing position argument.");

            int movesIndex;

            switch (tokens[1])
            {
                case "startpos":
                    Engine.LoadPosition(Fen.StartingFenString);
                    movesIndex = 2;
                    break;

                case "fen":
                    if (tokens.Length < 8)
                        throw new FormatException("Incomplete FEN string.");

                    string fen = string.Join(" ", tokens, 2, 6);
                    Engine.LoadPosition(fen);
                    movesIndex = 8;
                    break;

                default:
                    throw new FormatException("Unknown position argument.");
            }

            // Apply moves if the command contains a moves section.
            if (movesIndex < tokens.Length)
            {
                if (tokens[movesIndex] != "moves")
                    throw new FormatException("Expected 'moves' keyword.");

                for (int i = movesIndex + 1; i < tokens.Length; i++)
                {
                    Move move = Move.Parse(tokens[i]);
                    Engine.MakeMove(move);
                }
            }
        }
    }
}
