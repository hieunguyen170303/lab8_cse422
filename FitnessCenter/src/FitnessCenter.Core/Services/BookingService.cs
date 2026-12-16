using FitnessCenter.Core.Bookings;
using FitnessCenter.Core.Classes;
using FitnessCenter.Core.Common;
using FitnessCenter.Core.Members;
using FitnessCenter.Core.Repositories;

namespace FitnessCenter.Core.Services;

/// <summary>All booking rules live here (and in the domain), never in controllers.</summary>
public class BookingService
{
    private readonly IRepository<Booking> _bookings;
    private readonly IRepository<Member> _members;
    private readonly IRepository<FitnessClass> _classes;
    private readonly TimeProvider _clock;

    // Stops two simultaneous requests from taking the last seat.
    private readonly object _sync = new();

    public BookingService(IRepository<Booking> bookings, IRepository<Member> members,
        IRepository<FitnessClass> classes, TimeProvider clock)
    {
        _bookings = bookings;
        _members = members;
        _classes = classes;
        _clock = clock;
    }

    public IReadOnlyList<Booking> GetForClass(Guid classId) =>
        _bookings.Find(b => b.FitnessClass.Id == classId && b.IsActive)
            .OrderBy(b => b.BookedAt).ToList();

    public IReadOnlyList<Booking> GetForMember(Guid memberId) =>
        _bookings.Find(b => b.Member.Id == memberId && b.IsActive)
            .OrderBy(b => b.FitnessClass.Slot.Start).ToList();

    public Booking Book(Guid memberId, Guid classId)
    {
        lock (_sync)
        {
            var member = _members.GetById(memberId) ?? throw new BusinessRuleException("Member not found.");
            var fitnessClass = _classes.GetById(classId) ?? throw new BusinessRuleException("Class not found.");

            if (fitnessClass.IsCancelled)
                throw new BusinessRuleException("This class has been cancelled.");
            EnsureNotStarted(fitnessClass);
            if (GetForClass(classId).Any(b => b.Member.Id == memberId))
                throw new BusinessRuleException($"{member.Name} has already booked this class.");
            if (fitnessClass.IsFull(GetForClass(classId).Count))
                throw new BusinessRuleException("This class is full.");
            EnsureCanAttend(member, fitnessClass.Slot, classId);

            var booking = new Booking(member, fitnessClass, _clock.GetLocalNow().DateTime);
            _bookings.Add(booking);
            return booking;
        }
    }

    /// <summary>Membership, plan limit and overlap rules for a member at a given time.</summary>
    public void EnsureCanAttend(Member member, TimeSlot slot, Guid classId)
    {
        var membership = member.Membership;
        if (membership is null || !membership.IsActiveOn(slot.Start))
            throw new BusinessRuleException($"{member.Name} has no active membership on the class date.");

        var others = GetForMember(member.Id).Where(b => b.FitnessClass.Id != classId).ToList();

        int bookedThisMonth = others.Count(b =>
            b.FitnessClass.Slot.Start.Year == slot.Start.Year
            && b.FitnessClass.Slot.Start.Month == slot.Start.Month);
        if (!membership.Plan.AllowsAnotherClass(bookedThisMonth))
            throw new BusinessRuleException($"{member.Name} has reached the plan limit for this month.");

        if (others.Any(b => b.FitnessClass.Slot.Overlaps(slot)))
            throw new BusinessRuleException($"{member.Name} has another booking at the same time.");
    }

    public void Cancel(Guid bookingId)
    {
        var booking = _bookings.GetById(bookingId) ?? throw new BusinessRuleException("Booking not found.");
        EnsureNotStarted(booking.FitnessClass);
        booking.Cancel();
    }

    public void RemoveForClass(Guid classId)
    {
        foreach (var booking in _bookings.Find(b => b.FitnessClass.Id == classId))
            _bookings.Remove(booking.Id);
    }

    private void EnsureNotStarted(FitnessClass fitnessClass)
    {
        if (fitnessClass.Slot.Start <= _clock.GetLocalNow().DateTime)
            throw new BusinessRuleException("This class has already started.");
    }
}
