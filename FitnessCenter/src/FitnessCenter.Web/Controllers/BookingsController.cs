using FitnessCenter.Core.Services;
using Microsoft.AspNetCore.Mvc;

namespace FitnessCenter.Web.Controllers;

public class BookingsController : AppController
{
    private readonly BookingService _bookings;

    public BookingsController(BookingService bookings) => _bookings = bookings;

    [HttpPost]
    public IActionResult Book(Guid classId, Guid memberId)
    {
        TryRun(() => _bookings.Book(memberId, classId), "Class booked.");
        return RedirectToAction("Details", "Classes", new { id = classId });
    }

    [HttpPost]
    public IActionResult Cancel(Guid id, Guid classId)
    {
        TryRun(() => _bookings.Cancel(id), "Booking cancelled.");
        return RedirectToAction("Details", "Classes", new { id = classId });
    }
}
