namespace RepairNet.API.Models
{
    public class WorkOrder
    {
        public int Id { get; set; }
        public int RequestId { get; set; }
        public MaintenanceRequest Request { get; set; } = null!;
        public int AssignmentId { get; set; }
        public RequestAssignemnt Assignment { get; set; } = null!;
        public int ContractorId { get; set; }
        public Contractor Contractor { get; set; } = null!;
        public int WorkerId { get; set; }
        public ContractorWorker Worker { get; set; } = null!;
        public DateTime? PlannedStart { get; set; }
        public DateTime? PlannedEnd { get; set; }
        public DateTime? ActualStart { get; set; }
        public DateTime? ActualEnd { get; set; }
        public string? Description { get; set; }
        public string? ContractorNotes { get; set; }
        public decimal TotalCost { get; set; }
        public string Status { get; set; } = "Assigned";
    }
}
