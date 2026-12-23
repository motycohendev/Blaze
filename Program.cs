using Blaze.Core;
using Blaze.UCI;

while (true)
{
    string? command = Console.ReadLine();

    if (UCI.ProcessCommand(command))
    {
        break;
    }
}