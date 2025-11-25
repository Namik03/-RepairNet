namespace RepairNet.API.Models
{
    public class User
    {

        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public int PhoneNumber { get; set;}
        public byte ProfilImagePath {  get; set; }
        public bool Status {  get; set; }
        public DateTime CreatedAt { get; set; }
        public int RoleId { get; set; }
        public Role Role { get; set; }
        public int DefaultBuildingId {  get; set; }
    }
}
