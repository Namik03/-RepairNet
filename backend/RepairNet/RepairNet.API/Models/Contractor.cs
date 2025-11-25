namespace RepairNet.API.Models
{
    public class Contractor
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ContactPerson { get; set; }
        public int Phone { get; set; }
        public string Email { get; set; }
        public string? Address {get; set; }
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
