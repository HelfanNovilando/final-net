using System.Text.Json.Serialization;
namespace IPhoneRental.Models;

public class Customer
{
    public int Id { get; set; }
    public string FullName { get; set; }
    public string KtpNumber { get; set; }
    public string Phone { get; set; }
    public string KycStatus { get; set; } = "Pending";
    [JsonIgnore] public List<Rental> Rentals { get; set; }
}