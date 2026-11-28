namespace RepairNet.API.Models
{
    public class MaintenanceRequest
    {
        public int Id {  get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public DateTime? ClosedAt { get; set; }
        public int CreatedById { get; set; }
        public User CreatedBy { get; set; } = null!;
        public int BuildingId { get; set; }
        public Building Building { get; set; } = null!;
        public int? UnitId { get; set; }
        public Unit? Unit { get; set; }
        public string? CommonAreaLocation { get; set; }
        public int IssueTypeId { get; set; }
        public IssueType IssueType { get; set; } = null!;
        public int PriorityId { get; set; }
        public Priority Priority { get; set; } = null!;
        public int StatusId { get; set; }
        public RequestStatus Status { get; set; } = null!;
        public byte[] RowVersion { get; set; } = [];
        
    }
}
