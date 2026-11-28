namespace RepairNet.API.Models
{
    public class ContractorWorker
    {
        public int Id { get; set; }
        public int ContractorId { get; set; }
        public Contractor Contractor { get; set; } = null!;
        public int UserId { get; set; }
        public User User { get; set; } = null!;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Specialization { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
