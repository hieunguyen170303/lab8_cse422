using FitnessCenter.Core.Common;
using FitnessCenter.Core.Payments;
using FitnessCenter.Core.Plans;
using FitnessCenter.Core.Pricing;
using FitnessCenter.Core.Repositories;

namespace FitnessCenter.Core.Services;

public class MembershipService
{
    private readonly MemberService _members;
    private readonly IPlanCatalog _plans;
    private readonly IFeeCalculator _fees;
    private readonly IPaymentGateway _gateway;
    private readonly IRepository<Payment> _payments;
    private readonly TimeProvider _clock;

    public MembershipService(MemberService members, IPlanCatalog plans, IFeeCalculator fees,
        IPaymentGateway gateway, IRepository<Payment> payments, TimeProvider clock)
    {
        _members = members;
        _plans = plans;
        _fees = fees;
        _gateway = gateway;
        _payments = payments;
        _clock = clock;
    }

    /// <summary>The membership starts only when the payment succeeds.</summary>
    public Payment Purchase(Guid memberId, string planCode, int months, string paymentMethod)
    {
        var member = _members.Get(memberId);
        var now = _clock.GetLocalNow().DateTime;
        if (member.Membership?.IsActiveOn(now) == true)
            throw new BusinessRuleException("This member already has an active membership.");

        var membership = new Membership(_plans.Create(planCode), now, months);
        var payment = new Payment(member, _fees.Calculate(membership.Plan, months), now);
        payment.Complete(_gateway.Charge(member.Code, payment.Amount, paymentMethod));
        _payments.Add(payment);

        if (payment.Status == PaymentStatus.Paid)
            member.StartMembership(membership);
        return payment;
    }

    public IReadOnlyList<Payment> GetPayments(Guid memberId) =>
        _payments.Find(p => p.Member.Id == memberId).OrderByDescending(p => p.CreatedAt).ToList();
}
