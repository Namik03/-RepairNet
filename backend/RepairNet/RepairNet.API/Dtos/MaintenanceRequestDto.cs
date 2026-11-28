using System.ComponentModel.DataAnnotations;

namespace RepairNet.API.Dtos;

public class MaintenanceRequestDto
{
    public int Id { get; set; }
    public string RequestNumber => $"RN-{Id:000000}";
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? ClosedAt { get; set; }
    public int BuildingId { get; set; }
    public string BuildingName { get; set; } = string.Empty;
    public int? UnitId { get; set; }
    public int? UnitNumber { get; set; }
    public string? CommonAreaLocation { get; set; }
    public int StatusId { get; set; }
    public string StatusName { get; set; } = string.Empty;
    public string? AssignmentState { get; set; }
    public int PriorityId { get; set; }
    public string PriorityName { get; set; } = string.Empty;
    public int IssueTypeId { get; set; }
    public string IssueTypeName { get; set; } = string.Empty;
    public string CreatedByName { get; set; } = string.Empty;
    public bool CanEdit { get; set; }
    public AssignmentDto? Assignment { get; set; }
    public WorkOrderDto? WorkOrder { get; set; }
    public RepairRatingDto? Rating { get; set; }
    public List<AttachmentDto> Attachments { get; set; } = [];
    public List<CommentDto> Comments { get; set; } = [];
    public List<StatusHistoryDto> StatusHistory { get; set; } = [];
}

public class CreateMaintenanceRequest
{
    [Required, StringLength(160, MinimumLength = 4)] public string Title { get; set; } = string.Empty;
    [Required, StringLength(4000, MinimumLength = 10)] public string Description { get; set; } = string.Empty;
    [Range(1, int.MaxValue)] public int BuildingId { get; set; }
    public int? UnitId { get; set; }
    [StringLength(160)] public string? CommonAreaLocation { get; set; }
    [Range(1, int.MaxValue)] public int PriorityId { get; set; }
    [Range(1, int.MaxValue)] public int IssueTypeId { get; set; }
    public List<IFormFile> Photos { get; set; } = [];
}

public class UpdateMaintenanceRequestDto
{
    [Required, StringLength(160, MinimumLength = 4)] public string Title { get; set; } = string.Empty;
    [Required, StringLength(4000, MinimumLength = 10)] public string Description { get; set; } = string.Empty;
    [Range(1, int.MaxValue)] public int PriorityId { get; set; }
    [Range(1, int.MaxValue)] public int IssueTypeId { get; set; }
}

public class CommentDto
{
    public int Id { get; set; }
    public string Text { get; set; } = string.Empty;
    public int AuthorId { get; set; }
    public string AuthorName { get; set; } = string.Empty;
    public string AuthorRole { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public List<AttachmentDto> Attachments { get; set; } = [];
}

public class CreateCommentDto
{
    [Required, StringLength(2000, MinimumLength = 1)] public string Text { get; set; } = string.Empty;
    public List<IFormFile> Photos { get; set; } = [];
}

public class AttachmentDto
{
    public int Id { get; set; }
    public string OriginalName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long SizeBytes { get; set; }
    public string Purpose { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public string Url { get; set; } = string.Empty;
}

public class StatusHistoryDto
{
    public int Id { get; set; }
    public string? PreviousStatus { get; set; }
    public string NewStatus { get; set; } = string.Empty;
    public string ChangedBy { get; set; } = string.Empty;
    public string? Note { get; set; }
    public DateTime ChangedAt { get; set; }
}

public class CreateRatingDto
{
    [Range(1, 5)] public int Score { get; set; }
    [StringLength(2000)] public string? Feedback { get; set; }
}

public class RepairRatingDto
{
    public int Score { get; set; }
    public string? Feedback { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class AssignmentDto
{
    public int Id { get; set; }
    public int WorkerId { get; set; }
    public string ContractorName { get; set; } = string.Empty;
    public string WorkerName { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;
    public DateTime AssignedAt { get; set; }
    public DateTime? AcceptedAt { get; set; }
    public DateTime? RejectedAt { get; set; }
    public bool IsActive { get; set; }
}

public class WorkOrderDto
{
    public int Id { get; set; }
    public DateTime? PlannedStart { get; set; }
    public DateTime? PlannedEnd { get; set; }
    public DateTime? ActualStart { get; set; }
    public DateTime? ActualEnd { get; set; }
    public int? DurationMinutes { get; set; }
    public string? Description { get; set; }
    public string? ContractorNotes { get; set; }
    public decimal TotalCost { get; set; }
    public string Status { get; set; } = string.Empty;
    public List<MaterialDto> Materials { get; set; } = [];
}

public class MaterialDto
{
    public int Id { get; set; }
    [Required, StringLength(160)] public string Name { get; set; } = string.Empty;
    [Range(typeof(decimal), "0.001", "1000000")] public decimal Quantity { get; set; }
    [Required, StringLength(30)] public string Unit { get; set; } = "piece";
    [Range(typeof(decimal), "0", "1000000")] public decimal? UnitPrice { get; set; }
    public decimal TotalPrice { get; set; }
}
