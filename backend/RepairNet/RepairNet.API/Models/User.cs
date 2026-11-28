namespace RepairNet.API.Models
{
    public class User
    {

        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string? ProfileImagePath { get; set; }
        public bool Status {  get; set; }
        public DateTime CreatedAt { get; set; }
        public int RoleId { get; set; }
        public Role Role { get; set; } = null!;
        public int? DefaultBuildingId { get; set; }
        public Building? DefaultBuilding { get; set; }
    }
}
