namespace RepairNet.API.Models;

public class RequestStatusHistory
{
    public int Id { get; set; }
    public int RequestId { get; set; }
    public MaintenanceRequest Request { get; set; } = null!;
    public int? PreviousStatusId { get; set; }
    public RequestStatus? PreviousStatus { get; set; }
    public int NewStatusId { get; set; }
    public RequestStatus NewStatus { get; set; } = null!;
    public int ChangedById { get; set; }
    public User ChangedBy { get; set; } = null!;
    public string? Note { get; set; }
    public DateTime ChangedAt { get; set; }
}
