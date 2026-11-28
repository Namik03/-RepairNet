using System.ComponentModel.DataAnnotations;

namespace RepairNet.API.Dtos;

public class UserDto
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public bool Status { get; set; }
    public int RoleId { get; set; }
    public string Role { get; set; } = string.Empty;
    public int? DefaultBuildingId { get; set; }
}

public class CreateUserDto
{
    [Required, StringLength(80, MinimumLength = 2)] public string FirstName { get; set; } = string.Empty;
    [Required, StringLength(80, MinimumLength = 2)] public string LastName { get; set; } = string.Empty;
    [Required, EmailAddress, StringLength(254)] public string Email { get; set; } = string.Empty;
    [Required, StringLength(100, MinimumLength = 8)] public string Password { get; set; } = string.Empty;
    [Phone, StringLength(30)] public string? PhoneNumber { get; set; }
    [Range(1, 4)] public int RoleId { get; set; }
    public int? DefaultBuildingId { get; set; }
    public int? UnitId { get; set; }
    public int? ContractorId { get; set; }
    [StringLength(160)] public string? Specialization { get; set; }
}

public class UpdateUserDto
{
    [Required, StringLength(80)] public string FirstName { get; set; } = string.Empty;
    [Required, StringLength(80)] public string LastName { get; set; } = string.Empty;
    [Required, EmailAddress] public string Email { get; set; } = string.Empty;
    [Phone, StringLength(30)] public string? PhoneNumber { get; set; }
    public bool Status { get; set; }
    [Range(1, 4)] public int RoleId { get; set; }
    public int? DefaultBuildingId { get; set; }
}

public class MembershipDto
{
    [Range(1, int.MaxValue)] public int BuildingId { get; set; }
    [Range(1, int.MaxValue)] public int UnitId { get; set; }
}
