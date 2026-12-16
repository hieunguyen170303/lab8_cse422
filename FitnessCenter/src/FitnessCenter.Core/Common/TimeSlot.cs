namespace FitnessCenter.Core.Common;

public record TimeSlot
{
    public DateTime Start { get; }
    public DateTime End { get; }

    public TimeSlot(DateTime start, DateTime end)
    {
        if (end <= start)
            throw new BusinessRuleException("End time must be after start time.");
        Start = start;
        End = end;
    }

    // Back-to-back classes (one ends when the other starts) do not overlap.
    public bool Overlaps(TimeSlot other) => Start < other.End && other.Start < End;
}
