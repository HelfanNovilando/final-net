using System.Diagnostics;
using IPhoneRental.Data;
using IPhoneRental.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace IPhoneRental.Controllers;

[ApiExplorerSettings(IgnoreApi = true)]
public class HomeController : Controller
{
    private readonly AppDbContext _db;
    public HomeController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var today = DateTime.Today;
        ViewBag.TotalDevices = await _db.Devices.CountAsync();
        ViewBag.TotalCustomers = await _db.Customers.CountAsync();
        ViewBag.ActiveRentals = await _db.Rentals.CountAsync(r => r.Status == "Active");
        ViewBag.Overdue = await _db.Rentals.CountAsync(r => r.Status == "Active" && r.EndDate < today);
        ViewBag.Customers = await _db.Customers.ToListAsync();
        ViewBag.Devices = await _db.Devices.ToListAsync();
        return View();
    }

    public IActionResult Privacy() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() =>
        View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}