using IPhoneRental.Data;
using IPhoneRental.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace IPhoneRental.Controllers.Api;

[ApiController]
[Route("api/devices")]
public class DevicesApiController : ControllerBase
{
    private readonly AppDbContext _db;
    public DevicesApiController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Device>>> GetAll([FromQuery] string status = null)
    {
        var q = _db.Devices.AsQueryable();
        if (!string.IsNullOrEmpty(status)) q = q.Where(d => d.Status == status);
        return await q.ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Device>> Get(int id)
    {
        var d = await _db.Devices.FindAsync(id);
        return d == null ? NotFound() : d;
    }

    [HttpPost]
    public async Task<ActionResult<Device>> Create(Device d)
    {
        d.Id = 0;
        _db.Devices.Add(d);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = d.Id }, d);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Device d)
    {
        if (id != d.Id) return BadRequest("Id tidak cocok");
        if (!await _db.Devices.AnyAsync(x => x.Id == id)) return NotFound();
        _db.Entry(d).State = EntityState.Modified;
        await _db.SaveChangesAsync();
        return Ok(d);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var d = await _db.Devices.FindAsync(id);
        if (d == null) return NotFound();
        if (await _db.Rentals.AnyAsync(r => r.DeviceId == id))
            return BadRequest("Perangkat masih terkait transaksi sewa");
        _db.Devices.Remove(d);
        await _db.SaveChangesAsync();
        return Ok(new { message = $"Perangkat {id} dihapus" });
    }
}