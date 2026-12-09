using System.ComponentModel.DataAnnotations.Schema;
namespace IPhoneRental.Models;

public class Rental
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public Customer Customer { get; set; }
    public int DeviceId { get; set; }
    public Device Device { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public DateTime? ReturnDate { get; set; }
    [Column(TypeName = "decimal(12,2)")] public decimal TotalPrice { get; set; }
    [Column(TypeName = "decimal(12,2)")] public decimal DepositAmount { get; set; }
    [Column(TypeName = "decimal(12,2)")] public decimal LateFee { get; set; }
    public string Status { get; set; } = "Active";
}