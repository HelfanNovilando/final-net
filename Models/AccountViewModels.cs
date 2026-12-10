using System.ComponentModel.DataAnnotations;
namespace IPhoneRental.Models;

public class LoginViewModel
{
    [Required(ErrorMessage = "Email wajib diisi"), EmailAddress(ErrorMessage = "Format email tidak valid")]
    public string Email { get; set; }

    [Required(ErrorMessage = "Password wajib diisi"), DataType(DataType.Password)]
    public string Password { get; set; }
}

public class RegisterViewModel : IValidatableObject
{
    [Required(ErrorMessage = "Pilih jenis akun")]
    public string Role { get; set; } = Roles.Pembeli;

    [Required(ErrorMessage = "Nama wajib diisi"), StringLength(100)]
    public string FullName { get; set; }

    [Required(ErrorMessage = "Email wajib diisi"), EmailAddress(ErrorMessage = "Format email tidak valid"), StringLength(150)]
    public string Email { get; set; }

    [Required(ErrorMessage = "Password wajib diisi"), MinLength(6, ErrorMessage = "Password minimal 6 karakter"), DataType(DataType.Password)]
    public string Password { get; set; }

    [Required(ErrorMessage = "Ulangi password"), Compare(nameof(Password), ErrorMessage = "Password tidak sama"), DataType(DataType.Password)]
    public string ConfirmPassword { get; set; }

    public string KtpNumber { get; set; }
    public string Phone { get; set; }
    public string AdminCode { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (Role == Roles.Pembeli)
        {
            if (KtpNumber == null || KtpNumber.Length != 16 || !KtpNumber.All(char.IsAsciiDigit))
                yield return new ValidationResult("No. KTP harus 16 digit angka", new[] { nameof(KtpNumber) });
            if (string.IsNullOrWhiteSpace(Phone))
                yield return new ValidationResult("Telepon wajib diisi", new[] { nameof(Phone) });
        }
        else if (Role != Roles.Admin)
            yield return new ValidationResult("Jenis akun tidak valid", new[] { nameof(Role) });
    }
}
