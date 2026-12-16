using FitnessCenter.Core.Common;

namespace FitnessCenter.Infrastructure;

/// <summary>Registered as a singleton, so the whole application shares one instance.</summary>
public class AppLogger : IAppLogger
{
    private const int MaxEntries = 200;
    private readonly Queue<string> _entries = new();
    private readonly object _sync = new();

    public IReadOnlyList<string> Entries
    {
        get { lock (_sync) return _entries.Reverse().ToList(); }
    }

    public void Log(string message)
    {
        var entry = $"{DateTime.Now:dd/MM HH:mm:ss} {message}";
        lock (_sync)
        {
            _entries.Enqueue(entry);
            if (_entries.Count > MaxEntries) _entries.Dequeue();
        }
        Console.WriteLine(entry);
    }
}
