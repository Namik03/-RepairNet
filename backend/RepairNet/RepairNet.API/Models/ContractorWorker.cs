namespace RepairNet.API.Models
{
    public class ContractorWorker
    {
        public int Id { get; set; }
        public int ContractorId { get; set; }
        public Contractor Contractor { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int Phone { get; set; }
        public string Email { get; set; }
        public string Specialization { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
