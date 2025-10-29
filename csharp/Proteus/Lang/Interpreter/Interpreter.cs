using Proteus.Lang.IR;

namespace Proteus.Lang.Interpreter;

/// <summary>
/// Main interpreter orchestrator that manages bidirectional protocol execution.
///
/// Original Rust file: src/lang/interpreter/mod.rs (117 lines)
///
/// The interpreter runs two concurrent forwarding directions:
/// - AppToNet: reads from application, processes, writes to network
/// - NetToApp: reads from network, processes, writes to application
///
/// Both directions share crypto state and coordinate via task synchronization.
/// </summary>
public class Interpreter
{
    /// <summary>
    /// Run the interpreter with the given protocol specification
    /// </summary>
    public static async Task RunAsync(
        ITaskProvider protospec,
        Dictionary<string, string> options)
    {
        // TODO: Implement interpreter execution
        // 1. Create two Loader instances (one for each direction)
        // 2. Run them concurrently with tokio::join! equivalent (Task.WhenAll)
        // 3. Handle task synchronization between directions
        // 4. Share crypto state between directions
        throw new NotImplementedException("Interpreter not yet implemented. See Rust version in src/lang/interpreter/mod.rs");
    }
}

/// <summary>
/// Task loader that steps through the task graph and executes programs.
///
/// Original Rust file: src/lang/interpreter/loader.rs (137 lines)
///
/// The loader:
/// - Gets tasks from the TaskProvider (task graph)
/// - Wraps tasks in Program objects
/// - Executes programs on the VM
/// - Synchronizes with opposite direction using async notifications
/// </summary>
public class Loader
{
    private readonly ITaskProvider _provider;
    private readonly VirtualMachine _vm;

    public Loader(ITaskProvider provider, VirtualMachine vm)
    {
        _provider = provider ?? throw new ArgumentNullException(nameof(provider));
        _vm = vm ?? throw new ArgumentNullException(nameof(vm));
    }

    /// <summary>
    /// Execute the task graph
    /// </summary>
    public async Task ExecuteAsync()
    {
        var currentTask = _provider.GetInitTask();

        while (true)
        {
            // Execute current task
            var program = new Program(currentTask);
            await program.ExecuteAsync(_vm);

            // Get next tasks
            var nextTasks = _provider.GetNextTasks(currentTask.Id);

            // Handle task set (InTask, OutTask, or both)
            currentTask = nextTasks switch
            {
                TaskSet.InTask inTask => inTask.Task,
                TaskSet.OutTask outTask => outTask.Task,
                TaskSet.InAndOutTasks both => both.Pair.InTask, // TODO: handle synchronization
                _ => throw new InvalidOperationException("Unknown task set type")
            };
        }
    }
}

/// <summary>
/// Program wrapper for executing a sequence of instructions.
///
/// Original Rust file: src/lang/interpreter/program.rs (34 lines)
/// </summary>
public class Program
{
    private readonly Task _task;

    public Program(Task task)
    {
        _task = task ?? throw new ArgumentNullException(nameof(task));
    }

    /// <summary>
    /// Execute all instructions in this program
    /// </summary>
    public async Task ExecuteAsync(VirtualMachine vm)
    {
        foreach (var instruction in _task.Instructions)
        {
            await vm.ExecuteAsync(instruction);
        }
    }
}
