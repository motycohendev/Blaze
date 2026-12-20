using Blaze.Core;
using Blaze.UCI;

Console.WriteLine(Square.None.Index);

while (true)
{
    string? command = Console.ReadLine();

    if (UCI.ProcessCommand(command))
    {
        break;
    }
}