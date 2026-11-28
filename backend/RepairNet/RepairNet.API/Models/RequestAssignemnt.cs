namespace RepairNet.API.Models
{
    public class RequestAssignemnt
    {
        public int Id { get; set; }
        public int RequestId { get; set; }
        public MaintenanceRequest Request { get; set; } = null!;
        public int ContractorId { get; set; }
        public Contractor Contractor { get; set; } = null!;
        public int WorkerId { get; set; }
        public ContractorWorker Worker { get; set; } = null!;
        public DateTime AssignetAt { get; set; }
        public DateTime? AcceptedAt { get; set; }
        public DateTime? RejectedAt { get; set; }
        public string? Notes { get; set; } 
        public bool IsActive { get; set; }
        public byte[] RowVersion { get; set; } = [];

    }
}
