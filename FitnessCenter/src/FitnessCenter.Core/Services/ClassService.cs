using FitnessCenter.Core.Classes;
using FitnessCenter.Core.Common;
using FitnessCenter.Core.Members;
using FitnessCenter.Core.Notifications;
using FitnessCenter.Core.Repositories;

namespace FitnessCenter.Core.Services;

public class ClassService
{
    private readonly IRepository<FitnessClass> _classes;
    private readonly IRepository<Trainer> _trainers;
    private readonly BookingService _bookings;
    private readonly IClassNotifier _notifier;
    private readonly IClassCache _cache;
    private readonly TimeProvider _clock;

    public ClassService(IRepository<FitnessClass> classes, IRepository<Trainer> trainers,
        BookingService bookings, IClassNotifier notifier, IClassCache cache, TimeProvider clock)
    {
        _classes = classes;
        _trainers = trainers;
        _bookings = bookings;
        _notifier = notifier;
        _cache = cache;
        _clock = clock;
    }

    public IReadOnlyList<Trainer> GetTrainers() => _trainers.GetAll().OrderBy(t => t.Name).ToList();

    public FitnessClass Get(Guid id) =>
        _classes.GetById(id) ?? throw new BusinessRuleException("Class not found.");

    public FitnessClass Add(string title, Guid trainerId, DateTime start, int minutes, int capacity)
    {
        EnsureFuture(start);
        var fitnessClass = new FitnessClass(title, GetTrainer(trainerId),
            new TimeSlot(start, start.AddMinutes(minutes)), capacity);
        _classes.Add(fitnessClass);
        _cache.Invalidate();
        return fitnessClass;
    }

    public void Update(Guid id, string title, Guid trainerId, DateTime start, int minutes, int capacity)
    {
        var fitnessClass = Get(id);
        var slot = new TimeSlot(start, start.AddMinutes(minutes));
        var booked = _bookings.GetForClass(id).Select(b => b.Member).ToList();

        if (slot != fitnessClass.Slot)
        {
            EnsureFuture(start);
            foreach (var member in booked)
                _bookings.EnsureCanAttend(member, slot, id);
        }

        void OnChanged(object? sender, ClassEventArgs e) => _notifier.Notify(booked, e.Message);

        fitnessClass.Changed += OnChanged;
        try
        {
            fitnessClass.Update(title, GetTrainer(trainerId), slot, capacity, booked.Count);
        }
        finally
        {
            fitnessClass.Changed -= OnChanged;
        }
        _cache.Invalidate();
    }

    public void Cancel(Guid id)
    {
        var fitnessClass = Get(id);
        EnsureFuture(fitnessClass.Slot.Start);
        // Read the bookings first: they stop being active once the class is cancelled.
        var booked = _bookings.GetForClass(id).Select(b => b.Member).ToList();

        void OnCancelled(object? sender, ClassEventArgs e) => _notifier.Notify(booked, e.Message);

        fitnessClass.Cancelled += OnCancelled;
        try
        {
            fitnessClass.Cancel();
        }
        finally
        {
            fitnessClass.Cancelled -= OnCancelled;
        }
        _cache.Invalidate();
    }

    public void Delete(Guid id)
    {
        var fitnessClass = Get(id);
        // Deleting an upcoming class must still tell the booked members.
        if (!fitnessClass.IsCancelled && fitnessClass.Slot.Start > _clock.GetLocalNow().DateTime)
            Cancel(id);
        _bookings.RemoveForClass(id);
        _classes.Remove(id);
        _cache.Invalidate();
    }

    private Trainer GetTrainer(Guid id) =>
        _trainers.GetById(id) ?? throw new BusinessRuleException("Trainer not found.");

    private void EnsureFuture(DateTime start)
    {
        if (start <= _clock.GetLocalNow().DateTime)
            throw new BusinessRuleException("The class must be in the future.");
    }
}
