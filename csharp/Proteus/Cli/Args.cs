using System.CommandLine;
using System.CommandLine.Invocation;

namespace Proteus.Cli;

/// <summary>
/// CLI argument parsing and command handling.
///
/// Original Rust files:
/// - src/cli/args.rs (92 lines)
/// - src/cli/mod.rs (47 lines)
///
/// Uses System.CommandLine (similar to Rust's clap crate).
///
/// Supported commands:
/// - socks: Run as SOCKS proxy
/// - pt: Run as pluggable transport
/// - check: Check and validate a protocol specification file
/// </summary>
public static class CliArgs
{
    public static RootCommand CreateRootCommand()
    {
        var rootCommand = new RootCommand("Proteus: establish network communication tunnels using programmable protocols");

        // Global options
        var logLevelOption = new Option<string>(
            aliases: new[] { "--log-level", "-l" },
            getDefaultValue: () => "info",
            description: "Filter log messages more verbose than the given level");

        var logFilterOption = new Option<string?>(
            aliases: new[] { "--log-filter", "-f" },
            description: "Override log filters using env_logger directives");

        rootCommand.AddGlobalOption(logLevelOption);
        rootCommand.AddGlobalOption(logFilterOption);

        // Subcommands
        rootCommand.AddCommand(CreateSocksCommand());
        rootCommand.AddCommand(CreatePtCommand());
        rootCommand.AddCommand(CreateCheckCommand());

        return rootCommand;
    }

    private static Command CreateSocksCommand()
    {
        var command = new Command("socks", "Proxy network traffic through proteus tunnels using a SOCKS API");
        command.SetHandler(() =>
        {
            Console.WriteLine("SOCKS mode not yet implemented");
            return Task.CompletedTask;
        });
        return command;
    }

    private static Command CreatePtCommand()
    {
        var command = new Command("pt", "Proxy network traffic through proteus tunnels using the pluggable transport v1 API");
        command.SetHandler(() =>
        {
            Console.WriteLine("PT mode not yet implemented");
            return Task.CompletedTask;
        });
        return command;
    }

    private static Command CreateCheckCommand()
    {
        var protocolArg = new Argument<string>("protocol", "The path to a specification file that defines the protocol to use");
        var numBytesOption = new Option<int>(
            aliases: new[] { "--num-bytes", "-n" },
            getDefaultValue: () => 1024,
            description: "Number of bytes to transfer using the protocol");

        var command = new Command("check", "Locally compile and check a protocol specification file for correctness");
        command.AddArgument(protocolArg);
        command.AddOption(numBytesOption);

        command.SetHandler((string protocol, int numBytes) =>
        {
            return CheckProtocolAsync(protocol, numBytes);
        }, protocolArg, numBytesOption);

        return command;
    }

    private static async Task CheckProtocolAsync(string protocolPath, int numBytes)
    {
        Console.WriteLine($"Checking protocol: {protocolPath}");
        Console.WriteLine($"Transfer size: {numBytes} bytes");

        // TODO: Implement protocol checking
        // 1. Parse PSF file
        // 2. Compile to task graph
        // 3. Run mock test with specified byte count
        Console.WriteLine("Check functionality not yet implemented");

        await Task.CompletedTask;
    }
}
