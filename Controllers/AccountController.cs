using System.Security.Claims;
using IPhoneRental.Data;
using IPhoneRental.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace IPhoneRental.Controllers;

[ApiExplorerSettings(IgnoreApi = true)]
[AutoValidateAntiforgeryToken]
public class AccountController : Controller
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _config;
    private readonly PasswordHasher<AppUser> _hasher = new();

    public AccountController(AppDbContext db, IConfiguration config)
    {
        _db = db;
        _config = config;
    }

    [HttpGet]
    public IActionResult Login() =>
        User.Identity.IsAuthenticated ? RedirectToAction("Index", "Home") : View(new LoginViewModel());

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel m)
    {
        if (!ModelState.IsValid) return View(m);

        var email = m.Email.Trim().ToLowerInvariant();
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);
        if (user == null || _hasher.VerifyHashedPassword(user, user.PasswordHash, m.Password) == PasswordVerificationResult.Failed)
        {
            ModelState.AddModelError("", "Email atau password salah");
            return View(m);
        }

        await SignInAsync(user);
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult Register() =>
        User.Identity.IsAuthenticated ? RedirectToAction("Index", "Home") : View(new RegisterViewModel());

    [HttpPost]
    public async Task<IActionResult> Register(RegisterViewModel m)
    {
        if (!ModelState.IsValid) return View(m);

        var email = m.Email.Trim().ToLowerInvariant();
        if (await _db.Users.AnyAsync(u => u.Email == email))
            ModelState.AddModelError(nameof(m.Email), "Email sudah terdaftar");

        if (m.Role == Roles.Admin)
        {
            // Tanpa kode ini siapa pun bisa menjadikan dirinya admin
            var code = _config["AdminRegistrationCode"];
            if (string.IsNullOrEmpty(code) || m.AdminCode != code)
                ModelState.AddModelError(nameof(m.AdminCode), "Kode admin salah");
        }
        else if (await _db.Customers.AnyAsync(c => c.KtpNumber == m.KtpNumber))
            ModelState.AddModelError(nameof(m.KtpNumber), "No. KTP sudah terdaftar, silakan hubungi admin");

        if (!ModelState.IsValid) return View(m);

        var user = new AppUser { FullName = m.FullName.Trim(), Email = email, Role = m.Role };
        user.PasswordHash = _hasher.HashPassword(user, m.Password);
        if (m.Role == Roles.Pembeli)
            user.Customer = new Customer { FullName = user.FullName, KtpNumber = m.KtpNumber, Phone = m.Phone.Trim(), KycStatus = "Unverified" };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        await SignInAsync(user);
        return RedirectToAction("Index", "Home");
    }

    [HttpPost, Authorize]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync();
        return RedirectToAction(nameof(Login));
    }

    public IActionResult Denied() => RedirectToAction("Index", "Home");

    private Task SignInAsync(AppUser user)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.FullName),
            new(ClaimTypes.Role, user.Role)
        };
        if (user.CustomerId != null) claims.Add(new Claim("CustomerId", user.CustomerId.ToString()));
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        return HttpContext.SignInAsync(new ClaimsPrincipal(identity));
    }
}
