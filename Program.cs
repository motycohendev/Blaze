using Blaze.UCI;
using UCI uci = new(enableLogging: true);


while (true)
{
    string? command = Console.ReadLine();

    if (command == null || uci.ProcessCommand(command))
        break;
}