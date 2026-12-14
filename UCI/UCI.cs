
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
                    break;

                case "go":
                    Console.WriteLine("bestmove e2e4");
                    break;

                case "stop":
                    break;

                case "quit":
                    return true;

                default:
                    Console.WriteLine($"Unknown command: {command}");
                    break;
            }

            return false;
        }
    }
}
