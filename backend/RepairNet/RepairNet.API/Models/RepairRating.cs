namespace RepairNet.API.Models;

public class RepairRating
{
    public int Id { get; set; }
    public int RequestId { get; set; }
    public MaintenanceRequest Request { get; set; } = null!;
    public int RatedById { get; set; }
    public User RatedBy { get; set; } = null!;
    public int Score { get; set; }
    public string? Feedback { get; set; }
    public DateTime CreatedAt { get; set; }
}
