using FitnessCenter.Core.Payments;
using FitnessCenter.Core.Plans;
using FitnessCenter.Core.Services;
using FitnessCenter.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace FitnessCenter.Web.Controllers;

public class MembersController : AppController
{
    private readonly MemberService _members;
    private readonly MembershipService _memberships;
    private readonly BookingService _bookings;
    private readonly IPlanCatalog _plans;

    public MembersController(MemberService members, MembershipService memberships,
        BookingService bookings, IPlanCatalog plans)
    {
        _members = members;
        _memberships = memberships;
        _bookings = bookings;
        _plans = plans;
    }

    public IActionResult Index(string? q)
    {
        ViewData["Query"] = q;
        return View(_members.Search(q));
    }

    public IActionResult Details(Guid id) => ViewOrNotFound(() => new MemberDetails(
        _members.Get(id), _plans.GetAll(), _bookings.GetForMember(id), _memberships.GetPayments(id)));

    public IActionResult Create() => View(new MemberForm());

    [HttpPost]
    public IActionResult Create(MemberForm form)
    {
        if (ModelState.IsValid && TryRun(
                () => _members.Add(form.Code, form.Name, form.Email, form.Phone, form.Channel),
                "Member added."))
            return RedirectToAction(nameof(Index));
        return View(form);
    }

    public IActionResult Edit(Guid id) => ViewOrNotFound(() =>
    {
        var m = _members.Get(id);
        return new MemberForm
        {
            Id = m.Id, Code = m.Code, Name = m.Name,
            Email = m.Contact.Email, Phone = m.Contact.Phone, Channel = m.PreferredChannel
        };
    });

    [HttpPost]
    public IActionResult Edit(Guid id, MemberForm form)
    {
        if (ModelState.IsValid && TryRun(
                () => _members.Update(id, form.Name, form.Email, form.Phone, form.Channel),
                "Member updated."))
            return RedirectToAction(nameof(Index));
        return View(form);
    }

    [HttpPost]
    public IActionResult Delete(Guid id)
    {
        TryRun(() => _members.Delete(id), "Member deleted.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Buy(Guid id, string planCode, int months, string paymentMethod)
    {
        Payment? payment = null;
        if (TryRun(() => payment = _memberships.Purchase(id, planCode, months, paymentMethod)))
        {
            if (payment!.Status == PaymentStatus.Paid)
                TempData["Success"] = $"Paid {payment.Amount:N0} VND. Membership is active.";
            else
                TempData["Error"] = "Payment failed. The membership was not activated.";
        }
        return RedirectToAction(nameof(Details), new { id });
    }
}
