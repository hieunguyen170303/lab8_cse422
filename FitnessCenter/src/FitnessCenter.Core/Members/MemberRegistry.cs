namespace FitnessCenter.Core.Members;

public class MemberRegistry
{
    private readonly List<string> _memberNames = new();

    public IReadOnlyList<string> MemberNames => _memberNames.AsReadOnly();

    public void AddMember(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        _memberNames.Add(name.Trim());
    }
}
