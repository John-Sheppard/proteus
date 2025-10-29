namespace Proteus.Lang.IR;

public interface ITaskProvider
{
    Task GetInitTask();
    TaskSet GetNextTasks(TaskID lastTask);
}

public struct TaskID : IEquatable<TaskID>
{
    private readonly int _id;

    public TaskID(int id) => _id = id;

    public int IntoInner() => _id;

    public static implicit operator int(TaskID taskId) => taskId._id;
    public static implicit operator TaskID(int id) => new(id);

    public bool Equals(TaskID other) => _id == other._id;
    public override bool Equals(object? obj) => obj is TaskID other && Equals(other);
    public override int GetHashCode() => _id.GetHashCode();
    public static bool operator ==(TaskID left, TaskID right) => left.Equals(right);
    public static bool operator !=(TaskID left, TaskID right) => !left.Equals(right);
}

public class TaskPair
{
    public Task InTask { get; }
    public Task OutTask { get; }

    public TaskPair(Task inTask, Task outTask)
    {
        InTask = inTask ?? throw new ArgumentNullException(nameof(inTask));
        OutTask = outTask ?? throw new ArgumentNullException(nameof(outTask));
    }
}

public abstract class TaskSet
{
    public sealed class InTask : TaskSet
    {
        public Task Task { get; }
        public InTask(Task task) => Task = task ?? throw new ArgumentNullException(nameof(task));
    }

    public sealed class OutTask : TaskSet
    {
        public Task Task { get; }
        public OutTask(Task task) => Task = task ?? throw new ArgumentNullException(nameof(task));
    }

    public sealed class InAndOutTasks : TaskSet
    {
        public TaskPair Pair { get; }
        public InAndOutTasks(TaskPair pair) => Pair = pair ?? throw new ArgumentNullException(nameof(pair));
    }
}

public class Task
{
    public List<InstructionV1> Instructions { get; }
    public TaskID Id { get; }

    public Task(List<InstructionV1> instructions, TaskID id)
    {
        Instructions = instructions ?? throw new ArgumentNullException(nameof(instructions));
        Id = id;
    }
}
