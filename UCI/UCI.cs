using Blaze.Logging;

namespace Blaze.UCI
{
    /// <summary>
    /// Handles communication between Blaze and a UCI-compatible chess GUI.
    /// </summary>
    public sealed class UCI : IDisposable
    {
        private readonly LogWriter logger;

        public UCI(bool enableLogging = false)
        {
            logger = new LogWriter(enableLogging);
            logger.Log("INFO: Blaze initialized.");
        }

        /// <summary>
        /// Processes a command received from the UCI interface.
        /// </summary>
        /// <param name="message">The command received from the GUI.</param>
        /// <returns>True if the engine should quit; otherwise, false.</returns>
        public bool ProcessCommand(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
                return false;

            logger.Log($"< {message}");

            string[] tokens = message.Split(' ',
                StringSplitOptions.RemoveEmptyEntries |
                StringSplitOptions.TrimEntries);

            switch (tokens[0])
            {
                case "uci":
                    Respond("id name Blaze");
                    Respond("id author ItsExtra");
                    Respond("uciok");
                    break;

                case "isready":
                    Respond("readyok");
                    break;

                case "ucinewgame":
                    break;

                case "position":
                    break;

                case "go":
                    break;

                case "stop":
                    break;

                case "quit":
                    return true;

                case "d":
                    break;

                default:
                    logger.Log($"WARN: Unknown command: {message}");
                    break;
            }

            return false;
        }

        /// <summary>
        /// Sends a response to the GUI and records it in the log.
        /// </summary>
        private void Respond(string message)
        {
            Console.WriteLine(message);
            logger.Log($"> {message}");
        }

        public void Dispose()
        {
            logger.Log("INFO: Blaze shutting down.");
            logger.Dispose();
        }
    }
}
