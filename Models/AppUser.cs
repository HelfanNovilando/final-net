namespace IPhoneRental.Models;

public static class Roles
{
    public const string Admin = "Admin";
    public const string Pembeli = "Pembeli";
}

public class AppUser
{
    public int Id { get; set; }
    public string FullName { get; set; }
    public string Email { get; set; }
    public string PasswordHash { get; set; }
    public string Role { get; set; }
    // Hanya terisi untuk akun pembeli
    public int? CustomerId { get; set; }
    public Customer Customer { get; set; }
}
