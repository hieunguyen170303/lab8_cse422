using FitnessCenter.Core.Bookings;
using FitnessCenter.Core.Common;
using FitnessCenter.Core.Members;
using FitnessCenter.Core.Repositories;

namespace FitnessCenter.Core.Services;

public class MemberService
{
    private readonly IRepository<Member> _members;
    private readonly IRepository<Booking> _bookings;

    public MemberService(IRepository<Member> members, IRepository<Booking> bookings)
    {
        _members = members;
        _bookings = bookings;
    }

    public IReadOnlyList<Member> Search(string? term = null) =>
        _members
            .Find(m => string.IsNullOrWhiteSpace(term)
                       || m.Name.Contains(term.Trim(), StringComparison.OrdinalIgnoreCase)
                       || m.Code.Contains(term.Trim(), StringComparison.OrdinalIgnoreCase))
            .OrderBy(m => m.Code)
            .ToList();

    public Member Get(Guid id) =>
        _members.GetById(id) ?? throw new BusinessRuleException("Member not found.");

    public Member Add(string code, string name, string email, string phone, NotificationChannel channel)
    {
        var member = new Member(code, name, new ContactInfo(email, phone), channel);
        if (_members.Find(m => m.Code == member.Code).Count > 0)
            throw new BusinessRuleException($"Member code {member.Code} is already used.");
        _members.Add(member);
        return member;
    }

    public void Update(Guid id, string name, string email, string phone, NotificationChannel channel) =>
        Get(id).Update(name, new ContactInfo(email, phone), channel);

    public void Delete(Guid id)
    {
        foreach (var booking in _bookings.Find(b => b.Member.Id == id))
            _bookings.Remove(booking.Id);
        _members.Remove(id);
    }
}
