using System.CommandLine;
using Proteus.Cli;

namespace Proteus;

/// <summary>
/// Main entry point for the Proteus application.
///
/// Proteus is a tool for establishing network communication tunnels to a proxy
/// server using network protocols that can be programmed by users.
///
/// This C# port is based on the Rust implementation at:
/// https://github.com/unblockable/proteus
///
/// Original Rust version: ~9,600 lines of code
/// </summary>
class Program
{
    static async Task<int> Main(string[] args)
    {
        Console.WriteLine("Proteus - Programmable Protocols for Network Tunneling");
        Console.WriteLine("C# Port (ported from Rust)");
        Console.WriteLine();

        var rootCommand = CliArgs.CreateRootCommand();
        return await rootCommand.InvokeAsync(args);
    }
}
