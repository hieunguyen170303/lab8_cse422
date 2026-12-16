using FitnessCenter.Core.Common;
using Microsoft.AspNetCore.Mvc;

namespace FitnessCenter.Web.Controllers;

/// <summary>Turns business rule errors into messages for the user.</summary>
public abstract class AppController : Controller
{
    protected bool TryRun(Action action, string? successMessage = null)
    {
        try
        {
            action();
            TempData["Success"] = successMessage;
            return true;
        }
        catch (BusinessRuleException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            TempData["Error"] = ex.Message;
            return false;
        }
    }

    protected IActionResult ViewOrNotFound<T>(Func<T> load)
    {
        try
        {
            return View(load());
        }
        catch (BusinessRuleException)
        {
            return NotFound();
        }
    }
}
