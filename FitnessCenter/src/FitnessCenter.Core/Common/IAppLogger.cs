namespace FitnessCenter.Core.Common;

public interface IAppLogger
{
    void Log(string message);
    IReadOnlyList<string> Entries { get; }
}
