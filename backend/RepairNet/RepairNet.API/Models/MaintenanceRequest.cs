namespace RepairNet.API.Models
{
    public class MaintenanceRequest
    {
        public int Id {  get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime ClosedAt { get; set; }
        public int CreatedById { get; set; }
        public User CreatedBy {  get; set; }
        public int BuildingId { get; set; }
        public Building Building { get; set; }
        public int UnitId { get; set; }
        public Unit Unit { get; set; }
        public int IssueTypeId { get; set; }
        public IssueType IssueType { get; set; }
        public int PriorityId { get; set; }
        public Priority Priority { get; set; }
        public int StatusId { get; set; }
        public RequestStatus Status { get; set; }
        
    }
}
