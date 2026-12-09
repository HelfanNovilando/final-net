using IPhoneRental.Data;
using IPhoneRental.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace IPhoneRental.Controllers.Api;

[ApiController]
[Route("api/customers")]
public class CustomersApiController : ControllerBase
{
    private readonly AppDbContext _db;
    public CustomersApiController(AppDbContext db) => _db = db;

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
        _db.Customers.Add(c);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = c.Id }, c);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Customer c)
    {
        if (id != c.Id) return BadRequest("Id tidak cocok");
        if (!await _db.Customers.AnyAsync(x => x.Id == id)) return NotFound();
        _db.Entry(c).State = EntityState.Modified;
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
        _db.Customers.Remove(c);
        await _db.SaveChangesAsync();
        return Ok(new { message = $"Pelanggan {id} dihapus" });
    }
}