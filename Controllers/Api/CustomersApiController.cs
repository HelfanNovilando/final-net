using IPhoneRental.Data;
using IPhoneRental.Models;
using IPhoneRental.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace IPhoneRental.Controllers.Api;

[ApiController]
[Route("api/customers")]
[Authorize(Roles = Roles.Admin)]
public class CustomersApiController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly ImageStorage _images;
    public CustomersApiController(AppDbContext db, ImageStorage images) { _db = db; _images = images; }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Customer>>> GetAll() =>
        await _db.Customers.ToListAsync();

    [HttpGet("{id}")]
    public async Task<ActionResult<Customer>> Get(int id)
    {
        var c = await _db.Customers.FindAsync(id);
        return c == null ? NotFound() : c;
    }

    [HttpPost]
    public async Task<ActionResult<Customer>> Create(Customer c)
    {
        c.Id = 0;
        c.KycNote = null;
        _db.Customers.Add(c);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = c.Id }, c);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Customer input)
    {
        if (id != input.Id) return BadRequest("Id tidak cocok");
        var c = await _db.Customers.FindAsync(id);
        if (c == null) return NotFound();
        if (input.KycStatus == "Verified" && c.KycStatus != "Verified" && !c.HasKtpPhoto && await HasAccount(id))
            return BadRequest("Pembeli belum mengupload foto KTP");

        // Field disalin satu per satu agar foto KTP tidak ikut terhapus
        c.FullName = input.FullName;
        c.KtpNumber = input.KtpNumber;
        c.Phone = input.Phone;
        c.KycStatus = input.KycStatus;
        if (c.KycStatus != "Rejected") c.KycNote = null;
        await _db.SaveChangesAsync();
        return Ok(c);
    }

    [HttpGet("{id}/ktp")]
    public async Task<IActionResult> KtpPhoto(int id)
    {
        var c = await _db.Customers.FindAsync(id);
        var path = _images.KtpPath(c?.KtpPhoto);
        if (path == null) return NotFound("Foto KTP belum ada");
        Response.Headers.CacheControl = "no-store";
        return PhysicalFile(path, ImageStorage.ContentType(path));
    }

    public record RejectRequest(string Note);

    [HttpPost("{id}/reject")]
    public async Task<IActionResult> Reject(int id, RejectRequest request)
    {
        var c = await _db.Customers.FindAsync(id);
        if (c == null) return NotFound();
        if (string.IsNullOrWhiteSpace(request.Note)) return BadRequest("Alasan penolakan wajib diisi");
        c.KycStatus = "Rejected";
        c.KycNote = request.Note.Trim();
        await _db.SaveChangesAsync();
        return Ok(c);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var c = await _db.Customers.FindAsync(id);
        if (c == null) return NotFound();
        if (await _db.Rentals.AnyAsync(r => r.CustomerId == id))
            return BadRequest("Pelanggan masih memiliki transaksi sewa");
        _db.Customers.Remove(c); // akun login pembeli ikut terhapus (cascade)
        await _db.SaveChangesAsync();
        _images.DeleteKtp(c.KtpPhoto);
        return Ok(new { message = $"Pelanggan {id} dihapus" });
    }

    private Task<bool> HasAccount(int customerId) => _db.Users.AnyAsync(u => u.CustomerId == customerId);
}
