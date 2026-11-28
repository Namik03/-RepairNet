using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RepairNet.API.Context;
using RepairNet.API.Dtos;
using RepairNet.API.ENUMS;
using RepairNet.API.Models;
using RepairNet.API.Security;
using RepairNet.API.Services;

namespace RepairNet.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MaintenanceRequestController : ControllerBase
{
    private readonly MyDbContext _db;
    private readonly RequestAccessService _access;
    private readonly FileStorageService _files;

    public MaintenanceRequestController(MyDbContext db, RequestAccessService access, FileStorageService files)
    {
        _db = db;
        _access = access;
        _files = files;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<MaintenanceRequestDto>>> GetRequests(
        [FromQuery] int? buildingId, [FromQuery] int? statusId, [FromQuery] int? issueTypeId,
        [FromQuery] int? priorityId, [FromQuery] bool? completed, [FromQuery] string? search,
        [FromQuery] string sort = "newest")
    {
        var query = BaseQuery();
        query = _access.Scope(query, User);
        if (buildingId.HasValue) query = query.Where(r => r.BuildingId == buildingId);
        if (statusId.HasValue) query = query.Where(r => r.StatusId == statusId);
        if (issueTypeId.HasValue) query = query.Where(r => r.IssueTypeId == issueTypeId);
        if (priorityId.HasValue) query = query.Where(r => r.PriorityId == priorityId);
        if (completed.HasValue)
            query = completed.Value ? query.Where(r => r.StatusId == (int)RequestsStatusENUM.Resolved) : query.Where(r => r.StatusId != (int)RequestsStatusENUM.Resolved);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(r => r.Title.Contains(term) || r.Description.Contains(term) || r.Building.Name.Contains(term) ||
                (r.Unit != null && r.Unit.UnitNumber.ToString()!.Contains(term)) || r.IssueType.Name.Contains(term));
        }
        query = sort switch
        {
            "oldest" => query.OrderBy(r => r.CreatedAt),
            "priority" => query.OrderByDescending(r => r.Priority.SortOrder).ThenByDescending(r => r.CreatedAt),
            "status" => query.OrderBy(r => r.Status.Order).ThenByDescending(r => r.CreatedAt),
            _ => query.OrderByDescending(r => r.CreatedAt)
        };

        var currentUserId = User.GetUserId();
        var data = await query.Take(500).Select(r => new MaintenanceRequestDto
        {
            Id = r.Id, Title = r.Title, Description = r.Description, CreatedAt = r.CreatedAt, UpdatedAt = r.UpdatedAt,
            ClosedAt = r.ClosedAt, BuildingId = r.BuildingId, BuildingName = r.Building.Name, UnitId = r.UnitId,
            UnitNumber = r.Unit != null ? r.Unit.UnitNumber : null, CommonAreaLocation = r.CommonAreaLocation,
            StatusId = r.StatusId, StatusName = r.Status.Name, PriorityId = r.PriorityId, PriorityName = r.Priority.Name,
            AssignmentState = _db.RequestAssignemnt.Where(a => a.RequestId == r.Id && a.IsActive).Select(a => a.AcceptedAt.HasValue ? "Accepted" : "Assigned").FirstOrDefault(),
            IssueTypeId = r.IssueTypeId, IssueTypeName = r.IssueType.Name,
            CreatedByName = r.CreatedBy.FirstName + " " + r.CreatedBy.LastName,
            CanEdit = r.CreatedById == currentUserId && r.StatusId == (int)RequestsStatusENUM.New && !_db.RequestAssignemnt.Any(a => a.RequestId == r.Id && a.IsActive)
        }).ToListAsync();
        return Ok(data);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<MaintenanceRequestDto>> GetRequest(int id)
    {
        var request = await _access.Scope(BaseQuery(), User).SingleOrDefaultAsync(r => r.Id == id);
        if (request is null) return NotFound();
        return Ok(await BuildDetailsAsync(request));
    }

    [Authorize(Policy = "TenantOnly")]
    [HttpPost]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(30 * 1024 * 1024)]
    public async Task<IActionResult> Create([FromForm] CreateMaintenanceRequest dto)
    {
        var userId = User.GetUserId();
        var user = await _db.User.SingleAsync(u => u.Id == userId);
        if (dto.Title.Trim().Length < 4 || dto.Description.Trim().Length < 10)
            return BadRequest(new ValidationProblemDetails(new Dictionary<string, string[]> { ["request"] = ["Title must contain at least 4 and description at least 10 non-space characters."] }));
        if (user.DefaultBuildingId != dto.BuildingId)
            return Forbid();
        if (!await _db.IssueType.AnyAsync(x => x.Id == dto.IssueTypeId) || !await _db.Priority.AnyAsync(x => x.Id == dto.PriorityId))
            return BadRequest(new ValidationProblemDetails(new Dictionary<string, string[]> { ["lookups"] = ["Issue type or priority is invalid."] }));
        if (dto.UnitId is null && string.IsNullOrWhiteSpace(dto.CommonAreaLocation))
            return BadRequest(new ValidationProblemDetails(new Dictionary<string, string[]> { ["location"] = ["Choose your unit or describe a common-area location."] }));
        if (dto.UnitId.HasValue && !await _db.Unit.AnyAsync(u => u.Id == dto.UnitId && u.BuildingId == dto.BuildingId && (u.OccupantId == userId || u.OwnerId == userId)))
            return Forbid();

        var now = DateTime.UtcNow;
        var request = new MaintenanceRequest
        {
            Title = dto.Title.Trim(), Description = dto.Description.Trim(), BuildingId = dto.BuildingId,
            UnitId = dto.UnitId, CommonAreaLocation = string.IsNullOrWhiteSpace(dto.CommonAreaLocation) ? null : dto.CommonAreaLocation.Trim(),
            PriorityId = dto.PriorityId, IssueTypeId = dto.IssueTypeId, StatusId = (int)RequestsStatusENUM.New,
            CreatedById = userId, CreatedAt = now, UpdatedAt = now
        };
        await using var transaction = await _db.Database.BeginTransactionAsync();
        List<Attachment> attachments = [];
        try
        {
            _db.MaintenanceRequest.Add(request);
            await _db.SaveChangesAsync();
            attachments = await _files.SaveAsync(dto.Photos, request.Id, userId, "Request");
            _db.Attachment.AddRange(attachments);
            _db.RequestStatusHistory.Add(new RequestStatusHistory
            {
                RequestId = request.Id, NewStatusId = (int)RequestsStatusENUM.New, ChangedById = userId,
                Note = "Request submitted", ChangedAt = now
            });
            await _db.SaveChangesAsync();
            await transaction.CommitAsync();
            return CreatedAtAction(nameof(GetRequest), new { id = request.Id }, new { id = request.Id });
        }
        catch (InvalidDataException ex)
        {
            await transaction.RollbackAsync();
            _files.Delete(attachments);
            return BadRequest(new ProblemDetails { Title = "Invalid attachment", Detail = ex.Message });
        }
        catch
        {
            await transaction.RollbackAsync();
            _files.Delete(attachments);
            throw;
        }
    }

    [Authorize(Policy = "TenantOnly")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateMaintenanceRequestDto dto)
    {
        var userId = User.GetUserId();
        if (dto.Title.Trim().Length < 4 || dto.Description.Trim().Length < 10)
            return BadRequest(new ValidationProblemDetails(new Dictionary<string, string[]> { ["request"] = ["Title must contain at least 4 and description at least 10 non-space characters."] }));
        var request = await _db.MaintenanceRequest.SingleOrDefaultAsync(r => r.Id == id && r.CreatedById == userId);
        if (request is null) return NotFound();
        if (request.StatusId != (int)RequestsStatusENUM.New || await _db.RequestAssignemnt.AnyAsync(a => a.RequestId == id && a.IsActive))
            return Conflict(new ProblemDetails { Title = "Request cannot be edited", Detail = "Only new, unprocessed requests can be edited." });
        if (!await _db.IssueType.AnyAsync(x => x.Id == dto.IssueTypeId) || !await _db.Priority.AnyAsync(x => x.Id == dto.PriorityId))
            return BadRequest(new ValidationProblemDetails(new Dictionary<string, string[]> { ["lookups"] = ["Issue type or priority is invalid."] }));
        request.Title = dto.Title.Trim();
        request.Description = dto.Description.Trim();
        request.IssueTypeId = dto.IssueTypeId;
        request.PriorityId = dto.PriorityId;
        request.UpdatedAt = DateTime.UtcNow;
        try { await _db.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException) { return Conflict(new ProblemDetails { Title = "Request changed", Detail = "The request was updated by another user. Refresh and try again." }); }
        return NoContent();
    }

    [HttpPost("{id:int}/comments")]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<CommentDto>> AddComment(int id, [FromForm] CreateCommentDto dto)
    {
        if (!await _access.CanAccessAsync(id, User)) return NotFound();
        if (string.IsNullOrWhiteSpace(dto.Text))
            return BadRequest(new ValidationProblemDetails(new Dictionary<string, string[]> { ["text"] = ["Comment text is required."] }));
        var userId = User.GetUserId();
        var comment = new Comment { RequestId = id, AuthorId = userId, Text = dto.Text.Trim(), CreatedAt = DateTime.UtcNow };
        await using var transaction = await _db.Database.BeginTransactionAsync();
        List<Attachment> attachments = [];
        try
        {
            _db.Comment.Add(comment);
            await _db.SaveChangesAsync();
            attachments = await _files.SaveAsync(dto.Photos, id, userId, "Comment", comment.Id);
            _db.Attachment.AddRange(attachments);
            var recipientIds = await ConversationRecipients(id).Where(x => x != userId).Distinct().ToListAsync();
            foreach (var recipientId in recipientIds)
                await _access.NotifyAsync(recipientId, id, "Comment", "New request comment", $"A new comment was added to RN-{id:000000}.");
            await _db.SaveChangesAsync();
            await transaction.CommitAsync();
            return Ok(new CommentDto { Id = comment.Id, Text = comment.Text, AuthorId = userId, AuthorName = User.Identity?.Name ?? "User", AuthorRole = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value ?? "", CreatedAt = comment.CreatedAt, Attachments = attachments.Select(ToAttachmentDto).ToList() });
        }
        catch (InvalidDataException ex)
        {
            await transaction.RollbackAsync();
            _files.Delete(attachments);
            return BadRequest(new ProblemDetails { Title = "Invalid attachment", Detail = ex.Message });
        }
        catch
        {
            await transaction.RollbackAsync();
            _files.Delete(attachments);
            throw;
        }
    }

    [Authorize(Policy = "TenantOnly")]
    [HttpPost("{id:int}/rating")]
    public async Task<IActionResult> Rate(int id, CreateRatingDto dto)
    {
        var userId = User.GetUserId();
        var request = await _db.MaintenanceRequest.SingleOrDefaultAsync(r => r.Id == id && r.CreatedById == userId);
        if (request is null) return NotFound();
        if (request.StatusId != (int)RequestsStatusENUM.Resolved)
            return Conflict(new ProblemDetails { Title = "Rating unavailable", Detail = "Only resolved requests can be rated." });
        if (await _db.RepairRating.AnyAsync(r => r.RequestId == id))
            return Conflict(new ProblemDetails { Title = "Already rated", Detail = "A request can be rated only once." });
        _db.RepairRating.Add(new RepairRating { RequestId = id, RatedById = userId, Score = dto.Score, Feedback = dto.Feedback?.Trim(), CreatedAt = DateTime.UtcNow });
        var workerUserId = await _db.RequestAssignemnt.Where(a => a.RequestId == id).OrderByDescending(a => a.AssignetAt).Select(a => (int?)a.Worker.UserId).FirstOrDefaultAsync();
        if (workerUserId.HasValue) await _access.NotifyAsync(workerUserId.Value, id, "RepairRated", "New repair rating", $"RN-{id:000000} received a {dto.Score}-star rating.");
        try { await _db.SaveChangesAsync(); }
        catch (DbUpdateException) { return Conflict(new ProblemDetails { Title = "Already rated", Detail = "A request can be rated only once." }); }
        return NoContent();
    }

    [HttpGet("attachments/{attachmentId:int}")]
    public async Task<IActionResult> DownloadAttachment(int attachmentId)
    {
        var attachment = await _db.Attachment.AsNoTracking().SingleOrDefaultAsync(a => a.Id == attachmentId);
        if (attachment is null || !await _access.CanAccessAsync(attachment.RequestId, User)) return NotFound();
        var path = _files.GetPath(attachment.StorageName);
        if (!System.IO.File.Exists(path)) return NotFound();
        return PhysicalFile(path, attachment.ContentType, fileDownloadName: null, enableRangeProcessing: true);
    }

    [HttpGet("dashboard")]
    public async Task<ActionResult<DashboardDto>> Dashboard()
    {
        var scoped = _access.Scope(_db.MaintenanceRequest.AsNoTracking(), User);
        var userId = User.GetUserId();
        var recent = await _access.Scope(BaseQuery(), User).OrderByDescending(r => r.UpdatedAt).Take(5).ToListAsync();
        var recentDtos = recent.Select(r => ToListDto(r, userId)).ToList();
        var requestIds = scoped.Select(r => r.Id);
        var activity = await _db.RequestStatusHistory.AsNoTracking().Where(h => requestIds.Contains(h.RequestId))
            .Include(h => h.PreviousStatus).Include(h => h.NewStatus).Include(h => h.ChangedBy)
            .OrderByDescending(h => h.ChangedAt).Take(8).Select(h => new StatusHistoryDto
            {
                Id = h.Id, PreviousStatus = h.PreviousStatus != null ? h.PreviousStatus.Name : null, NewStatus = h.NewStatus.Name,
                ChangedBy = h.ChangedBy.FirstName + " " + h.ChangedBy.LastName, Note = h.Note, ChangedAt = h.ChangedAt
            }).ToListAsync();
        return Ok(new DashboardDto
        {
            Total = await scoped.CountAsync(), New = await scoped.CountAsync(r => r.StatusId == (int)RequestsStatusENUM.New),
            Assigned = await scoped.CountAsync(r => _db.RequestAssignemnt.Any(a => a.RequestId == r.Id && a.IsActive)),
            InProgress = await scoped.CountAsync(r => r.StatusId == (int)RequestsStatusENUM.InProgress),
            Resolved = await scoped.CountAsync(r => r.StatusId == (int)RequestsStatusENUM.Resolved),
            UnreadNotifications = await _db.Notification.CountAsync(n => n.RecipientId == userId && !n.IsRead),
            AverageRating = await _db.RepairRating.Where(r => requestIds.Contains(r.RequestId)).Select(r => (double?)r.Score).AverageAsync(),
            RecentRequests = recentDtos, RecentActivity = activity
        });
    }

    private IQueryable<MaintenanceRequest> BaseQuery() => _db.MaintenanceRequest.AsNoTracking()
        .Include(r => r.Building).Include(r => r.Unit).Include(r => r.Status).Include(r => r.Priority)
        .Include(r => r.IssueType).Include(r => r.CreatedBy);

    private async Task<MaintenanceRequestDto> BuildDetailsAsync(MaintenanceRequest request)
    {
        var dto = ToListDto(request, User.GetUserId());
        var assignment = await _db.RequestAssignemnt.AsNoTracking().Include(a => a.Contractor).Include(a => a.Worker)
            .Where(a => a.RequestId == request.Id).OrderByDescending(a => a.AssignetAt).FirstOrDefaultAsync();
        if (assignment is not null)
            dto.Assignment = new AssignmentDto { Id = assignment.Id, WorkerId = assignment.WorkerId, ContractorName = assignment.Contractor.Name, WorkerName = assignment.Worker.FirstName + " " + assignment.Worker.LastName, Specialization = assignment.Worker.Specialization, AssignedAt = assignment.AssignetAt, AcceptedAt = assignment.AcceptedAt, RejectedAt = assignment.RejectedAt, IsActive = assignment.IsActive };
        if (assignment?.IsActive == true) dto.CanEdit = false;
        var workOrder = assignment is null
            ? null
            : await _db.WorkOrder.AsNoTracking().SingleOrDefaultAsync(w => w.AssignmentId == assignment.Id);
        if (workOrder is not null)
        {
            var materials = await _db.MaterialUsed.AsNoTracking().Where(m => m.WorkOrderId == workOrder.Id).Select(m => new MaterialDto { Id = m.Id, Name = m.Name, Quantity = m.Quantity, Unit = m.Unit, UnitPrice = m.UnitPrice, TotalPrice = m.TotalPrice }).ToListAsync();
            dto.WorkOrder = new WorkOrderDto { Id = workOrder.Id, PlannedStart = workOrder.PlannedStart, PlannedEnd = workOrder.PlannedEnd, ActualStart = workOrder.ActualStart, ActualEnd = workOrder.ActualEnd, DurationMinutes = workOrder.ActualStart.HasValue && workOrder.ActualEnd.HasValue ? (int)(workOrder.ActualEnd.Value - workOrder.ActualStart.Value).TotalMinutes : null, Description = workOrder.Description, ContractorNotes = workOrder.ContractorNotes, TotalCost = workOrder.TotalCost, Status = workOrder.Status, Materials = materials };
        }
        dto.Attachments = await _db.Attachment.AsNoTracking().Where(a => a.RequestId == request.Id && a.CommentId == null).OrderBy(a => a.CreatedAt).Select(a => new AttachmentDto { Id = a.Id, OriginalName = a.OriginalName, ContentType = a.ContentType, SizeBytes = a.SizeBytes, Purpose = a.Purpose, CreatedAt = a.CreatedAt, Url = $"api/MaintenanceRequest/attachments/{a.Id}" }).ToListAsync();
        var comments = await _db.Comment.AsNoTracking().Where(c => c.RequestId == request.Id).Include(c => c.Author).ThenInclude(a => a.Role).OrderBy(c => c.CreatedAt).ToListAsync();
        var commentIds = comments.Select(c => c.Id).ToList();
        var commentAttachments = await _db.Attachment.AsNoTracking().Where(a => a.CommentId != null && commentIds.Contains(a.CommentId.Value)).ToListAsync();
        dto.Comments = comments.Select(c => new CommentDto { Id = c.Id, Text = c.Text, AuthorId = c.AuthorId, AuthorName = c.Author.FirstName + " " + c.Author.LastName, AuthorRole = c.Author.Role.Name, CreatedAt = c.CreatedAt, Attachments = commentAttachments.Where(a => a.CommentId == c.Id).Select(ToAttachmentDto).ToList() }).ToList();
        dto.StatusHistory = await _db.RequestStatusHistory.AsNoTracking().Where(h => h.RequestId == request.Id).Include(h => h.PreviousStatus).Include(h => h.NewStatus).Include(h => h.ChangedBy).OrderBy(h => h.ChangedAt).Select(h => new StatusHistoryDto { Id = h.Id, PreviousStatus = h.PreviousStatus != null ? h.PreviousStatus.Name : null, NewStatus = h.NewStatus.Name, ChangedBy = h.ChangedBy.FirstName + " " + h.ChangedBy.LastName, Note = h.Note, ChangedAt = h.ChangedAt }).ToListAsync();
        dto.Rating = await _db.RepairRating.AsNoTracking().Where(r => r.RequestId == request.Id).Select(r => new RepairRatingDto { Score = r.Score, Feedback = r.Feedback, CreatedAt = r.CreatedAt }).SingleOrDefaultAsync();
        return dto;
    }

    private static MaintenanceRequestDto ToListDto(MaintenanceRequest r, int userId) => new()
    {
        Id = r.Id, Title = r.Title, Description = r.Description, CreatedAt = r.CreatedAt, UpdatedAt = r.UpdatedAt, ClosedAt = r.ClosedAt,
        BuildingId = r.BuildingId, BuildingName = r.Building.Name, UnitId = r.UnitId, UnitNumber = r.Unit?.UnitNumber,
        CommonAreaLocation = r.CommonAreaLocation, StatusId = r.StatusId, StatusName = r.Status.Name,
        PriorityId = r.PriorityId, PriorityName = r.Priority.Name, IssueTypeId = r.IssueTypeId, IssueTypeName = r.IssueType.Name,
        CreatedByName = r.CreatedBy.FirstName + " " + r.CreatedBy.LastName, CanEdit = r.CreatedById == userId && r.StatusId == (int)RequestsStatusENUM.New
    };

    private static AttachmentDto ToAttachmentDto(Attachment a) => new() { Id = a.Id, OriginalName = a.OriginalName, ContentType = a.ContentType, SizeBytes = a.SizeBytes, Purpose = a.Purpose, CreatedAt = a.CreatedAt, Url = $"api/MaintenanceRequest/attachments/{a.Id}" };

    private IQueryable<int> ConversationRecipients(int requestId)
    {
        var tenant = _db.MaintenanceRequest.Where(r => r.Id == requestId).Select(r => r.CreatedById);
        var manager = _db.MaintenanceRequest.Where(r => r.Id == requestId).Select(r => r.Building.ManagerId);
        var workers = _db.RequestAssignemnt.Where(a => a.RequestId == requestId && (a.IsActive || a.AcceptedAt != null)).OrderByDescending(a => a.AssignetAt).Select(a => a.Worker.UserId).Take(1);
        return tenant.Concat(manager).Concat(workers);
    }
}
