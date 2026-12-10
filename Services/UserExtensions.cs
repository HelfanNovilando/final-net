using System.Security.Claims;
namespace IPhoneRental.Services;

public static class UserExtensions
{
    public static int CustomerId(this ClaimsPrincipal user) =>
        int.TryParse(user.FindFirstValue("CustomerId"), out var id) ? id : 0;
}
