using IPhoneRental.Data;
using IPhoneRental.Models;
using IPhoneRental.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace IPhoneRental.Controllers.Api;

[ApiController]
[Route("api/rentals")]
[Authorize]
public class RentalsApiController : ControllerBase
{
    private readonly AppDbContext _db;
    public RentalsApiController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Rental>>> GetAll([FromQuery] string status = null)
    {
        var q = _db.Rentals.Include(r => r.Customer).Include(r => r.Device).AsQueryable();
        if (!string.IsNullOrEmpty(status)) q = q.Where(r => r.Status == status);
        if (!User.IsInRole(Roles.Admin))
        {
            var me = User.CustomerId();
            q = q.Where(r => r.CustomerId == me);
        }
        var list = await q.AsNoTracking().ToListAsync();
        if (!User.IsInRole(Roles.Admin)) list.ForEach(r => r.Device.Imei = null);
        return list;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Rental>> Get(int id)
    {
        var r = await _db.Rentals.AsNoTracking().Include(x => x.Customer).Include(x => x.Device)
                                 .FirstOrDefaultAsync(x => x.Id == id);
        if (r != null && !User.IsInRole(Roles.Admin) && r.CustomerId != User.CustomerId()) return NotFound();
        if (r != null && !User.IsInRole(Roles.Admin)) r.Device.Imei = null;
        return r == null ? NotFound() : r;
    }

    [HttpPost]
    public async Task<ActionResult<Rental>> Create(Rental r)
    {
        var isAdmin = User.IsInRole(Roles.Admin);
        if (!isAdmin)
        {
            // Pembeli hanya bisa menyewa atas nama sendiri
            r.CustomerId = User.CustomerId();
            r.ReturnDate = null;
            if (r.StartDate.Date < DateTime.Today) return BadRequest("Tanggal mulai tidak boleh di masa lalu");
        }
        var customer = await _db.Customers.FindAsync(r.CustomerId);
        if (customer == null) return BadRequest("Pelanggan tidak ditemukan");
        if (customer.KycStatus != "Verified") return BadRequest("Identitas belum diverifikasi admin");
        var device = await _db.Devices.FindAsync(r.DeviceId);
        if (device == null) return BadRequest("Perangkat tidak ditemukan");
        if (device.Status != "Available") return BadRequest("Perangkat sedang tidak tersedia");
        if (r.EndDate < r.StartDate) return BadRequest("Tanggal selesai harus setelah tanggal mulai");

        var days = Math.Max(1, (r.EndDate.Date - r.StartDate.Date).Days);
        r.Id = 0;
        r.Customer = null; r.Device = null;
        r.TotalPrice = days * device.DailyPrice;
        r.DepositAmount = device.Deposit;
        r.LateFee = 0;
        r.Status = "Active";
        device.Status = "Rented";

        _db.Rentals.Add(r);
        await _db.SaveChangesAsync();
        if (!isAdmin) device.Imei = null;
        r.Customer = customer; r.Device = device;
        r.Customer.Rentals = null; r.Device.Rentals = null;
        return CreatedAtAction(nameof(Get), new { id = r.Id }, r);
    }

    [HttpPut("{id}"), Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Update(int id, Rental input)
    {
        var r = await _db.Rentals.FindAsync(id);
        if (r == null) return NotFound();

        r.StartDate = input.StartDate;
        r.EndDate = input.EndDate;
        r.ReturnDate = input.ReturnDate;
        r.LateFee = input.LateFee;
        r.Status = input.Status;

        var device = await _db.Devices.FindAsync(r.DeviceId);
        if (device != null && (r.Status == "Completed" || r.Status == "Cancelled"))
            device.Status = "Available";

        await _db.SaveChangesAsync();
        return Ok(r);
    }

    [HttpDelete("{id}"), Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(int id)
    {
        var r = await _db.Rentals.FindAsync(id);
        if (r == null) return NotFound();
        var device = await _db.Devices.FindAsync(r.DeviceId);
        if (device != null && r.Status == "Active") device.Status = "Available";
        _db.Rentals.Remove(r);
        await _db.SaveChangesAsync();
        return Ok(new { message = $"Transaksi {id} dihapus" });
    }
}