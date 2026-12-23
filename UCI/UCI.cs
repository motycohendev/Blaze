
using Blaze.Core;
using Blaze.Notation;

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
                    Console.WriteLine("bestmove e2e4");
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
