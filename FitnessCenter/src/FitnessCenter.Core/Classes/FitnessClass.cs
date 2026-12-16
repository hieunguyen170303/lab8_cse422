using FitnessCenter.Core.Common;
using FitnessCenter.Core.Members;

namespace FitnessCenter.Core.Classes;

public class FitnessClass : IEntity
{
    public Guid Id { get; } = Guid.NewGuid();
    public string Title { get; private set; }
    public Trainer Trainer { get; private set; }
    public TimeSlot Slot { get; private set; }
    public int Capacity { get; private set; }
    public bool IsCancelled { get; private set; }

    public event EventHandler<ClassEventArgs>? Changed;
    public event EventHandler<ClassEventArgs>? Cancelled;

    public FitnessClass(string title, Trainer trainer, TimeSlot slot, int capacity)
    {
        Title = RequireTitle(title);
        Trainer = trainer ?? throw new ArgumentNullException(nameof(trainer));
        Slot = slot ?? throw new ArgumentNullException(nameof(slot));
        Capacity = RequireCapacity(capacity);
    }

    public bool IsFull(int bookedCount) => bookedCount >= Capacity;

    public void Update(string title, Trainer trainer, TimeSlot slot, int capacity, int bookedCount)
    {
        EnsureNotCancelled();
        ArgumentNullException.ThrowIfNull(trainer);
        ArgumentNullException.ThrowIfNull(slot);
        var newTitle = RequireTitle(title);
        if (RequireCapacity(capacity) < bookedCount)
            throw new BusinessRuleException($"Capacity cannot be lower than the {bookedCount} existing bookings.");

        bool membersAffected = newTitle != Title || trainer.Id != Trainer.Id || slot != Slot;
        Title = newTitle;
        Trainer = trainer;
        Slot = slot;
        Capacity = capacity;

        if (membersAffected)
            Changed?.Invoke(this, new ClassEventArgs($"Class '{Title}' changed: {Slot.Start:dd/MM HH:mm}, trainer {Trainer.Name}."));
    }

    public void Cancel()
    {
        EnsureNotCancelled();
        IsCancelled = true;
        Cancelled?.Invoke(this, new ClassEventArgs($"Class '{Title}' on {Slot.Start:dd/MM HH:mm} was cancelled."));
    }

    private void EnsureNotCancelled()
    {
        if (IsCancelled)
            throw new BusinessRuleException("This class has already been cancelled.");
    }

    private static string RequireTitle(string title) =>
        string.IsNullOrWhiteSpace(title)
            ? throw new BusinessRuleException("Class title is required.")
            : title.Trim();

    private static int RequireCapacity(int capacity) =>
        capacity > 0 ? capacity : throw new BusinessRuleException("Capacity must be greater than zero.");
}
