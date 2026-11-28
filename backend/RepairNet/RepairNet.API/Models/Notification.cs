namespace RepairNet.API.Models;

public class Notification
{
    public int Id { get; set; }
    public int RecipientId { get; set; }
    public User Recipient { get; set; } = null!;
    public int? RequestId { get; set; }
    public MaintenanceRequest? Request { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ReadAt { get; set; }
}
