namespace Blaze.UCI
{
    public static class UCI
    {
        public static bool ProcessCommand(string? command)
        {
            if (string.IsNullOrWhiteSpace(command))
            {
                return false;
            }

            string[] tokens = command.Trim().Split(' ');

            switch(tokens[0])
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