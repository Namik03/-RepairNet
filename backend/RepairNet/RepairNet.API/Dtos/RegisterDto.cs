using System.ComponentModel.DataAnnotations;

namespace RepairNet.API.Dtos;

public class RegisterDto
{
    [Required, StringLength(80, MinimumLength = 2)] public string FirstName { get; set; } = string.Empty;
    [Required, StringLength(80, MinimumLength = 2)] public string LastName { get; set; } = string.Empty;
    [Required, EmailAddress, StringLength(254)] public string Email { get; set; } = string.Empty;
    [Required, StringLength(100, MinimumLength = 8)] public string Password { get; set; } = string.Empty;
    [Phone, StringLength(30)] public string? PhoneNumber { get; set; }
    [Range(1, int.MaxValue)] public int DefaultBuildingId { get; set; }
    [Range(1, int.MaxValue)] public int UnitId { get; set; }
}
