namespace RepairNet.API.Models
{
    public class WorkOrder
    {
        public int Id { get; set; }
        public int RequestId { get; set; }
        public MaintenanceRequest Request { get; set; }
        public int ContractorId { get; set; }
        public Contractor Contractor { get; set; }
        public int WorkerId { get; set; }
        public ContractorWorker Worker { get; set; }
        public DateTime PlannedStart { get; set; }
        public DateTime PlannedEnd { get; set; }
        public DateTime? ActualStart { get; set; }
        public DateTime? ActualEnd { get; set; }
        public string Description { get; set; }
        public int? TotalCost { get; set; }
        public string Status { get; set; }
    }
}
