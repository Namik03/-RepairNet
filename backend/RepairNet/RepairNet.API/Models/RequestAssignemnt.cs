namespace RepairNet.API.Models
{
    public class RequestAssignemnt
    {
        public int Id { get; set; }
        public int RequestId { get; set; }
        public MaintenanceRequest Request { get; set; }
        public int ContractorId { get; set; }
        public int WorkerId { get; set; }
        public DateTime AssignetAt { get; set; }
        public DateTime? AcceptedAt { get; set; }
        public DateTime? RejectedAt { get; set; }
        public string? Notes { get; set; } 

    }
}
