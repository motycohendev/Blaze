using Blaze.Core.MoveGen;
using Blaze.UCI;

/*
 * Total nodes: 3205572366
Time: 256685.27 ms
Nodes per second: 12,488,337
 */



while (true)
{
    string? command = Console.ReadLine();

    if (UCI.ProcessCommand(command))
    {
        break;
    }
}