using IPhoneRental.Data;
using IPhoneRental.Models;
using IPhoneRental.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace IPhoneRental.Controllers.Api;

[ApiController]
[Route("api/devices")]
[Authorize]
public class DevicesApiController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly ImageStorage _images;
    public DevicesApiController(AppDbContext db, ImageStorage images) { _db = db; _images = images; }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Device>>> GetAll([FromQuery] string status = null)
    {
        var q = _db.Devices.AsQueryable();
        if (!string.IsNullOrEmpty(status)) q = q.Where(d => d.Status == status);
        var list = await q.AsNoTracking().ToListAsync();
        if (!User.IsInRole(Roles.Admin)) list.ForEach(d => d.Imei = null); // IMEI hanya untuk admin
        return list;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Device>> Get(int id)
    {
        var d = await _db.Devices.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (d != null && !User.IsInRole(Roles.Admin)) d.Imei = null;
        return d == null ? NotFound() : d;
    }

    [HttpPost, Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<Device>> Create(Device d)
    {
        d.Id = 0;
        d.ImageUrl = null;
        _db.Devices.Add(d);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = d.Id }, d);
    }

    [HttpPut("{id}"), Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Update(int id, Device input)
    {
        if (id != input.Id) return BadRequest("Id tidak cocok");
        var d = await _db.Devices.FindAsync(id);
        if (d == null) return NotFound();

        // ImageUrl sengaja tidak disalin agar gambar tidak hilang saat edit
        d.Model = input.Model;
        d.Storage = input.Storage;
        d.Color = input.Color;
        d.Imei = input.Imei;
        d.DailyPrice = input.DailyPrice;
        d.Deposit = input.Deposit;
        d.Status = input.Status;
        await _db.SaveChangesAsync();
        return Ok(d);
    }

    [HttpPost("{id}/image"), Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> UploadImage(int id, IFormFile file)
    {
        var d = await _db.Devices.FindAsync(id);
        if (d == null) return NotFound();
        var error = ImageStorage.Validate(file);
        if (error != null) return BadRequest(error);

        var old = d.ImageUrl;
        d.ImageUrl = await _images.SaveDeviceImageAsync(file);
        await _db.SaveChangesAsync();
        _images.DeleteDeviceImage(old);
        return Ok(d);
    }

    [HttpDelete("{id}"), Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(int id)
    {
        var d = await _db.Devices.FindAsync(id);
        if (d == null) return NotFound();
        if (await _db.Rentals.AnyAsync(r => r.DeviceId == id))
            return BadRequest("Perangkat masih terkait transaksi sewa");
        _db.Devices.Remove(d);
        await _db.SaveChangesAsync();
        _images.DeleteDeviceImage(d.ImageUrl);
        return Ok(new { message = $"Perangkat {id} dihapus" });
    }
}