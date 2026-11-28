using System.ComponentModel.DataAnnotations;

namespace RepairNet.API.Dtos;

public class AssignRequestDto
{
    [Range(1, int.MaxValue)] public int WorkerId { get; set; }
    [StringLength(1000)] public string? Notes { get; set; }
    public DateTime? PlannedStart { get; set; }
    public DateTime? PlannedEnd { get; set; }
}

public class AssignmentDecisionDto
{
    [StringLength(1000)] public string? Note { get; set; }
}

public class UpdateWorkOrderDto
{
    public DateTime? PlannedStart { get; set; }
    public DateTime? PlannedEnd { get; set; }
    [StringLength(4000)] public string? Description { get; set; }
    [StringLength(4000)] public string? ContractorNotes { get; set; }
    [Required] public List<MaterialDto> Materials { get; set; } = [];
}

public class ResolveRequestDto : UpdateWorkOrderDto
{
    public List<IFormFile> Photos { get; set; } = [];
}

public class DashboardDto
{
    public int Total { get; set; }
    public int New { get; set; }
    public int Assigned { get; set; }
    public int InProgress { get; set; }
    public int Resolved { get; set; }
    public int UnreadNotifications { get; set; }
    public double? AverageRating { get; set; }
    public List<MaintenanceRequestDto> RecentRequests { get; set; } = [];
    public List<StatusHistoryDto> RecentActivity { get; set; } = [];
}

public class NotificationDto
{
    public int Id { get; set; }
    public int? RequestId { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class ContractorWorkerDto
{
    public int Id { get; set; }
    public int ContractorId { get; set; }
    public string ContractorName { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;
}

public class ProfileDto
{
    public int UserId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string Role { get; set; } = string.Empty;
    public int? BuildingId { get; set; }
    public string? BuildingName { get; set; }
    public int? UnitNumber { get; set; }
    public string? ContractorName { get; set; }
    public string? Specialization { get; set; }
}
