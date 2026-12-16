namespace FitnessCenter.Core.Classes;

public class ClassEventArgs : EventArgs
{
    public string Message { get; }

    public ClassEventArgs(string message) => Message = message;
}
