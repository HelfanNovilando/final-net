using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
namespace IPhoneRental.Models;

public class Customer
{
    public int Id { get; set; }
    public string FullName { get; set; }
    public string KtpNumber { get; set; }
    public string Phone { get; set; }
    // Unverified (belum upload) | Pending | Verified | Rejected
    public string KycStatus { get; set; } = "Pending";
    // Nama file foto KTP di folder privat; tidak pernah dikirim ke browser
    [JsonIgnore] public string KtpPhoto { get; set; }
    public string KycNote { get; set; }
    [NotMapped] public bool HasKtpPhoto => !string.IsNullOrEmpty(KtpPhoto);
    [JsonIgnore] public List<Rental> Rentals { get; set; }
}
