using IPhoneRental.Data;
using IPhoneRental.Models;
using IPhoneRental.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace IPhoneRental.Controllers.Api;

// Data milik pembeli yang sedang login
[ApiController]
[Route("api/me")]
[Authorize(Roles = Roles.Pembeli)]
public class MeApiController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly ImageStorage _images;
    public MeApiController(AppDbContext db, ImageStorage images) { _db = db; _images = images; }

    [HttpGet]
    public async Task<ActionResult<Customer>> Get()
    {
        var c = await _db.Customers.FindAsync(User.CustomerId());
        return c == null ? NotFound() : c;
    }

    [HttpPost("ktp")]
    public async Task<IActionResult> UploadKtp(IFormFile file)
    {
        var c = await _db.Customers.FindAsync(User.CustomerId());
        if (c == null) return NotFound();
        if (c.KycStatus == "Verified") return BadRequest("Identitas Anda sudah terverifikasi");
        var error = ImageStorage.Validate(file);
        if (error != null) return BadRequest(error);

        var old = c.KtpPhoto;
        c.KtpPhoto = await _images.SaveKtpAsync(file);
        c.KycStatus = "Pending";
        c.KycNote = null;
        await _db.SaveChangesAsync();
        _images.DeleteKtp(old);
        return Ok(c);
    }
}
