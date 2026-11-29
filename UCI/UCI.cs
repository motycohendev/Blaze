using Blaze.Core;
using Blaze.ChessEngine;
using Blaze.Logging;
using Blaze.Notation;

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
                    HandlePosition(tokens);
                    break;

                case "go":
                    break;

                case "stop":
                    break;

                case "quit":
                    return true;

                case "d":
                    Fen.DisplayPosition();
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

        /// <summary>
        /// Handles UCI position commands.
        /// </summary>
        private void HandlePosition(string[] tokens)
        {
            if (tokens.Length < 2)
            {
                logger.Log("WARN: Invalid position command.");
                return;
            }

            try
            {
                switch (tokens[1])
                {
                    case "startpos":
                        Engine.LoadFen(Fen.StartingPosition);
                        break;

                    case "fen":
                        if (tokens.Length < 8)
                        {
                            logger.Log("WARN: Incomplete FEN command.");
                            return;
                        }

                        string fen = string.Join(' ', tokens, 2, 6);

                        Engine.LoadFen(fen);
                        break;

                    default:
                        logger.Log("WARN: Unknown position command.");
                        break;
                }
            }
            catch (FormatException ex)
            {
                logger.Log($"ERROR: Invalid FEN: {ex.Message}");
            }
            catch (ArgumentException ex)
            {
                logger.Log($"ERROR: Invalid position: {ex.Message}");
            }
        }
    }
}
