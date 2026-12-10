using System.Diagnostics;
using IPhoneRental.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace IPhoneRental.Controllers;

[ApiExplorerSettings(IgnoreApi = true)]
[Authorize]
public class HomeController : Controller
{
    // Halaman berbeda sesuai peran; data dimuat lewat API
    public IActionResult Index() => View(User.IsInRole(Roles.Admin) ? "Index" : "Pembeli");

    public IActionResult Privacy() => View();

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() =>
        View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}