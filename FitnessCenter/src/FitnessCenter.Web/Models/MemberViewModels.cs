using System.ComponentModel.DataAnnotations;
using FitnessCenter.Core.Bookings;
using FitnessCenter.Core.Members;
using FitnessCenter.Core.Payments;
using FitnessCenter.Core.Plans;

namespace FitnessCenter.Web.Models;

public class MemberForm
{
    public Guid Id { get; set; }

    [Required, StringLength(10)]
    [RegularExpression(@"^[A-Za-z0-9]+$", ErrorMessage = "Use letters and digits only.")]
    public string Code { get; set; } = "";

    [Required, StringLength(100)]
    public string Name { get; set; } = "";

    [Required, EmailAddress]
    public string Email { get; set; } = "";

    [Required, RegularExpression(@"^\+?\d{9,12}$", ErrorMessage = "Enter 9 to 12 digits.")]
    public string Phone { get; set; } = "";

    [Display(Name = "Notify by")]
    public NotificationChannel Channel { get; set; }
}

public record MemberDetails(
    Member Member,
    IReadOnlyList<MembershipPlan> Plans,
    IReadOnlyList<Booking> Bookings,
    IReadOnlyList<Payment> Payments);
