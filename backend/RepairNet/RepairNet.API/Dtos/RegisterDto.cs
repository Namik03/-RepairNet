namespace RepairNet.API.DTOs;

public class RegisterDto
{
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Password { get; set; } = "";

    
    public string? PhoneNumber { get; set; }

    public int RoleId { get; set; }
    public int DefaultBuildingId { get; set; }

    
    public byte? ProfilImagePath { get; set; }
}
