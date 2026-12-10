using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
namespace IPhoneRental.Models;

public class Device
{
    public int Id { get; set; }
    public string Model { get; set; }
    public string Storage { get; set; }
    public string Color { get; set; }
    public string Imei { get; set; }
    [Column(TypeName = "decimal(12,2)")] public decimal DailyPrice { get; set; }
    [Column(TypeName = "decimal(12,2)")] public decimal Deposit { get; set; }
    public string Status { get; set; } = "Available";
    // Diisi lewat POST api/devices/{id}/image
    public string ImageUrl { get; set; }
    [JsonIgnore] public List<Rental> Rentals { get; set; }
}