using IPhoneRental.Data;
using IPhoneRental.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace IPhoneRental.Controllers.Api;

[ApiController]
[Route("api/rentals")]
public class RentalsApiController : ControllerBase
{
    private readonly AppDbContext _db;
    public RentalsApiController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Rental>>> GetAll([FromQuery] string status = null)
    {
        var q = _db.Rentals.Include(r => r.Customer).Include(r => r.Device).AsQueryable();
        if (!string.IsNullOrEmpty(status)) q = q.Where(r => r.Status == status);
        return await q.ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Rental>> Get(int id)
    {
        var r = await _db.Rentals.Include(x => x.Customer).Include(x => x.Device)
                                 .FirstOrDefaultAsync(x => x.Id == id);
        return r == null ? NotFound() : r;
    }

    [HttpPost]
    public async Task<ActionResult<Rental>> Create(Rental r)
    {
        var customer = await _db.Customers.FindAsync(r.CustomerId);
        if (customer == null) return BadRequest("Pelanggan tidak ditemukan");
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
        return CreatedAtAction(nameof(Get), new { id = r.Id }, r);
    }

    [HttpPut("{id}")]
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

    [HttpDelete("{id}")]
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