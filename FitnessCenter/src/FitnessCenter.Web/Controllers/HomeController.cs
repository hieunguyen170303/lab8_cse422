using System.Diagnostics;
using FitnessCenter.Core.Common;
using FitnessCenter.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace FitnessCenter.Web.Controllers;

public class HomeController : Controller
{
    private readonly IAppLogger _logger;

    public HomeController(IAppLogger logger) => _logger = logger;

    public IActionResult Index() => View(_logger.Entries);

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() =>
        View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
