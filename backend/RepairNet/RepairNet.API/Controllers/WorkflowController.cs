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
[Route("api/workflow")]
public class WorkflowController : ControllerBase
{
    private readonly MyDbContext _db;
    private readonly FileStorageService _files;
    private readonly RequestAccessService _access;

    public WorkflowController(MyDbContext db, FileStorageService files, RequestAccessService access)
    {
        _db = db;
        _files = files;
        _access = access;
    }

    [Authorize(Policy = "ManagerOnly")]
    [HttpGet("workers")]
    public async Task<ActionResult<IEnumerable<ContractorWorkerDto>>> Workers() => Ok(await _db.ContractorWorker.AsNoTracking()
        .Where(w => w.IsActive && w.User.Status && w.User.RoleId == RoleNames.ContractorId)
        .OrderBy(w => w.Contractor.Name).ThenBy(w => w.FirstName)
        .Select(w => new ContractorWorkerDto { Id = w.Id, ContractorId = w.ContractorId, ContractorName = w.Contractor.Name, Name = w.FirstName + " " + w.LastName, Specialization = w.Specialization })
        .ToListAsync());

    [Authorize(Policy = "ManagerOnly")]
    [HttpPost("requests/{requestId:int}/assign")]
    public async Task<IActionResult> Assign(int requestId, AssignRequestDto dto)
    {
        var managerId = User.GetUserId();
        var request = await _db.MaintenanceRequest.Include(r => r.Building).SingleOrDefaultAsync(r => r.Id == requestId);
        if (request is null) return NotFound();
        if (!User.IsInRole(RoleNames.Administrator) && request.Building.ManagerId != managerId) return Forbid();
        if (request.StatusId != (int)RequestsStatusENUM.New)
            return Conflict(new ProblemDetails { Title = "Assignment unavailable", Detail = "Only new requests may be assigned." });
        if (dto.PlannedStart.HasValue && dto.PlannedEnd.HasValue && dto.PlannedEnd <= dto.PlannedStart)
            return BadRequest(new ValidationProblemDetails(new Dictionary<string, string[]> { ["plannedEnd"] = ["Planned end must be after planned start."] }));
        if (await _db.RequestAssignemnt.AnyAsync(a => a.RequestId == requestId && a.IsActive))
            return Conflict(new ProblemDetails { Title = "Already assigned", Detail = "This request already has an active assignment." });
        var worker = await _db.ContractorWorker.Include(w => w.User).SingleOrDefaultAsync(w => w.Id == dto.WorkerId && w.IsActive && w.User.Status && w.User.RoleId == RoleNames.ContractorId);
        if (worker is null) return BadRequest(new ValidationProblemDetails(new Dictionary<string, string[]> { ["workerId"] = ["The selected contractor worker is unavailable."] }));

        var assignment = new RequestAssignemnt { RequestId = requestId, ContractorId = worker.ContractorId, WorkerId = worker.Id, AssignetAt = DateTime.UtcNow, Notes = dto.Notes?.Trim(), IsActive = true };
        await using var transaction = await _db.Database.BeginTransactionAsync();
        _db.RequestAssignemnt.Add(assignment);
        try
        {
            await _db.SaveChangesAsync();
            _db.WorkOrder.Add(new WorkOrder { RequestId = requestId, AssignmentId = assignment.Id, ContractorId = worker.ContractorId, WorkerId = worker.Id, PlannedStart = dto.PlannedStart, PlannedEnd = dto.PlannedEnd, Status = "Assigned" });
            await _access.NotifyAsync(request.CreatedById, requestId, "Assignment", "Contractor assigned", $"A contractor was assigned to RN-{requestId:000000}.");
            await _access.NotifyAsync(worker.UserId, requestId, "Assignment", "New assignment", $"RN-{requestId:000000} was assigned to you.");
            request.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            await transaction.CommitAsync();
            return NoContent();
        }
        catch (DbUpdateException)
        {
            await transaction.RollbackAsync();
            return Conflict(new ProblemDetails { Title = "Assignment conflict", Detail = "The request was assigned by another manager. Refresh and try again." });
        }
    }

    [Authorize(Policy = "ContractorOnly")]
    [HttpGet("assignments")]
    public async Task<ActionResult<IEnumerable<MaintenanceRequestDto>>> Assignments([FromQuery] bool completed = false, [FromQuery] string? search = null, [FromQuery] int? issueTypeId = null, [FromQuery] DateTime? completedFrom = null, [FromQuery] DateTime? completedTo = null)
    {
        var userId = User.GetUserId();
        var requestIds = _db.RequestAssignemnt.Where(a => a.Worker.UserId == userId && (completed ? a.AcceptedAt != null && a.Request.StatusId == (int)RequestsStatusENUM.Resolved : a.IsActive)).Select(a => a.RequestId);
        var query = _db.MaintenanceRequest.AsNoTracking().Include(r => r.Building).Include(r => r.Unit).Include(r => r.Status).Include(r => r.Priority).Include(r => r.IssueType).Include(r => r.CreatedBy).Where(r => requestIds.Contains(r.Id));
        if (completed) query = query.Where(r => r.StatusId == (int)RequestsStatusENUM.Resolved);
        if (!string.IsNullOrWhiteSpace(search)) query = query.Where(r => r.Title.Contains(search.Trim()) || r.Building.Name.Contains(search.Trim()));
        if (issueTypeId.HasValue) query = query.Where(r => r.IssueTypeId == issueTypeId);
        if (completedFrom.HasValue) query = query.Where(r => r.ClosedAt >= completedFrom.Value.Date);
        if (completedTo.HasValue) query = query.Where(r => r.ClosedAt < completedTo.Value.Date.AddDays(1));
        return Ok(await query.OrderByDescending(r => r.UpdatedAt).Take(500).Select(r => new MaintenanceRequestDto { Id = r.Id, Title = r.Title, Description = r.Description, CreatedAt = r.CreatedAt, UpdatedAt = r.UpdatedAt, ClosedAt = r.ClosedAt, BuildingId = r.BuildingId, BuildingName = r.Building.Name, UnitId = r.UnitId, UnitNumber = r.Unit != null ? r.Unit.UnitNumber : null, CommonAreaLocation = r.CommonAreaLocation, StatusId = r.StatusId, StatusName = r.Status.Name, AssignmentState = _db.RequestAssignemnt.Where(a => a.RequestId == r.Id && a.IsActive).Select(a => a.AcceptedAt.HasValue ? "Accepted" : "Assigned").FirstOrDefault(), PriorityId = r.PriorityId, PriorityName = r.Priority.Name, IssueTypeId = r.IssueTypeId, IssueTypeName = r.IssueType.Name, CreatedByName = r.CreatedBy.FirstName + " " + r.CreatedBy.LastName }).ToListAsync());
    }

    [Authorize(Policy = "ManagerOnly")]
    [HttpPost("requests/{requestId:int}/reject")]
    public async Task<IActionResult> RejectRequest(int requestId, AssignmentDecisionDto dto)
    {
        var managerId = User.GetUserId();
        var request = await _db.MaintenanceRequest.Include(r => r.Building).SingleOrDefaultAsync(r => r.Id == requestId);
        if (request is null) return NotFound();
        if (!User.IsInRole(RoleNames.Administrator) && request.Building.ManagerId != managerId) return Forbid();
        if (request.StatusId != (int)RequestsStatusENUM.New || await _db.RequestAssignemnt.AnyAsync(a => a.RequestId == requestId && a.IsActive))
            return Conflict(new ProblemDetails { Title = "Invalid transition", Detail = "Only an unassigned new request can be rejected." });
        var now = DateTime.UtcNow;
        request.StatusId = (int)RequestsStatusENUM.Rejected;
        request.ClosedAt = now;
        request.UpdatedAt = now;
        _db.RequestStatusHistory.Add(new RequestStatusHistory { RequestId = requestId, PreviousStatusId = (int)RequestsStatusENUM.New, NewStatusId = (int)RequestsStatusENUM.Rejected, ChangedById = managerId, Note = string.IsNullOrWhiteSpace(dto.Note) ? "Request rejected" : dto.Note.Trim(), ChangedAt = now });
        await _access.NotifyAsync(request.CreatedById, requestId, "RequestRejected", "Request rejected", $"RN-{requestId:000000} was rejected. Review the status history for details.");
        try { await _db.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException) { return Conflict(new ProblemDetails { Title = "Request changed", Detail = "Refresh before retrying the transition." }); }
        return NoContent();
    }

    [Authorize(Policy = "ContractorOnly")]
    [HttpPost("assignments/{assignmentId:int}/accept")]
    public async Task<IActionResult> Accept(int assignmentId)
    {
        var assignment = await OwnAssignment(assignmentId);
        if (assignment is null) return NotFound();
        if (!assignment.IsActive || assignment.RejectedAt.HasValue) return Conflict(new ProblemDetails { Title = "Assignment inactive" });
        if (assignment.AcceptedAt.HasValue) return NoContent();
        assignment.AcceptedAt = DateTime.UtcNow;
        var workOrder = await _db.WorkOrder.SingleAsync(w => w.AssignmentId == assignment.Id);
        workOrder.Status = "Accepted";
        await _access.NotifyAsync(assignment.Request.CreatedById, assignment.RequestId, "AssignmentAccepted", "Assignment accepted", $"The contractor accepted RN-{assignment.RequestId:000000}.");
        try { await _db.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException) { return Conflict(new ProblemDetails { Title = "Request changed", Detail = "Refresh before retrying the transition." }); }
        return NoContent();
    }

    [Authorize(Policy = "ContractorOnly")]
    [HttpPost("assignments/{assignmentId:int}/reject")]
    public async Task<IActionResult> Reject(int assignmentId, AssignmentDecisionDto dto)
    {
        var assignment = await OwnAssignment(assignmentId);
        if (assignment is null) return NotFound();
        if (assignment.AcceptedAt.HasValue || !assignment.IsActive) return Conflict(new ProblemDetails { Title = "Assignment cannot be rejected" });
        assignment.RejectedAt = DateTime.UtcNow;
        assignment.IsActive = false;
        assignment.Notes = dto.Note?.Trim();
        var workOrder = await _db.WorkOrder.SingleAsync(w => w.AssignmentId == assignment.Id);
        workOrder.Status = "Rejected";
        await _access.NotifyAsync(assignment.Request.CreatedById, assignment.RequestId, "AssignmentRejected", "Assignment declined", $"The assignment for RN-{assignment.RequestId:000000} was declined and will be reassigned.");
        await _access.NotifyAsync(assignment.Request.Building.ManagerId, assignment.RequestId, "AssignmentRejected", "Contractor declined assignment", $"RN-{assignment.RequestId:000000} requires reassignment.");
        assignment.Request.UpdatedAt = DateTime.UtcNow;
        try { await _db.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException) { return Conflict(new ProblemDetails { Title = "Request changed", Detail = "Refresh before retrying the transition." }); }
        return NoContent();
    }

    [Authorize(Policy = "ContractorOnly")]
    [HttpPost("assignments/{assignmentId:int}/start")]
    public async Task<IActionResult> Start(int assignmentId)
    {
        var assignment = await OwnAssignment(assignmentId);
        if (assignment is null) return NotFound();
        if (!assignment.IsActive || !assignment.AcceptedAt.HasValue || assignment.Request.StatusId != (int)RequestsStatusENUM.New)
            return Conflict(new ProblemDetails { Title = "Invalid transition", Detail = "Accept an active, new assignment before starting work." });
        var now = DateTime.UtcNow;
        var workOrder = await _db.WorkOrder.SingleAsync(w => w.AssignmentId == assignment.Id);
        workOrder.ActualStart = now;
        workOrder.Status = "InProgress";
        assignment.Request.StatusId = (int)RequestsStatusENUM.InProgress;
        assignment.Request.UpdatedAt = now;
        _db.RequestStatusHistory.Add(new RequestStatusHistory { RequestId = assignment.RequestId, PreviousStatusId = (int)RequestsStatusENUM.New, NewStatusId = (int)RequestsStatusENUM.InProgress, ChangedById = User.GetUserId(), Note = "Intervention started", ChangedAt = now });
        await _access.NotifyAsync(assignment.Request.CreatedById, assignment.RequestId, "InterventionStarted", "Repair started", $"Work has started on RN-{assignment.RequestId:000000}.");
        try { await _db.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException) { return Conflict(new ProblemDetails { Title = "Request changed", Detail = "Refresh before retrying the transition." }); }
        return NoContent();
    }

    [Authorize(Policy = "ContractorOnly")]
    [HttpPut("assignments/{assignmentId:int}/work-order")]
    public async Task<IActionResult> UpdateWorkOrder(int assignmentId, UpdateWorkOrderDto dto)
    {
        var assignment = await OwnAssignment(assignmentId);
        if (assignment is null) return NotFound();
        if (!assignment.IsActive || assignment.Request.StatusId != (int)RequestsStatusENUM.InProgress) return Conflict(new ProblemDetails { Title = "Work order is read-only" });
        var validation = ValidateWorkOrder(dto);
        if (validation is not null) return validation;
        var workOrder = await _db.WorkOrder.SingleAsync(w => w.AssignmentId == assignmentId);
        ApplyWorkOrder(workOrder, dto);
        await ReplaceMaterials(workOrder, dto.Materials);
        assignment.Request.UpdatedAt = DateTime.UtcNow;
        try { await _db.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException) { return Conflict(new ProblemDetails { Title = "Request changed", Detail = "Refresh before retrying the update." }); }
        return NoContent();
    }

    [Authorize(Policy = "ContractorOnly")]
    [HttpPost("assignments/{assignmentId:int}/resolve")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Resolve(int assignmentId, [FromForm] ResolveRequestDto dto)
    {
        var assignment = await OwnAssignment(assignmentId);
        if (assignment is null) return NotFound();
        if (!assignment.IsActive || assignment.Request.StatusId != (int)RequestsStatusENUM.InProgress) return Conflict(new ProblemDetails { Title = "Invalid transition", Detail = "Only an active intervention can be resolved." });
        if (string.IsNullOrWhiteSpace(dto.Description) || dto.Description.Trim().Length < 10)
            return BadRequest(new ValidationProblemDetails(new Dictionary<string, string[]> { ["description"] = ["A repair description of at least 10 characters is required."] }));
        var validation = ValidateWorkOrder(dto);
        if (validation is not null) return validation;
        var now = DateTime.UtcNow;
        var workOrder = await _db.WorkOrder.SingleAsync(w => w.AssignmentId == assignmentId);
        if (!workOrder.ActualStart.HasValue || now < workOrder.ActualStart) return Conflict(new ProblemDetails { Title = "Invalid intervention duration" });
        ApplyWorkOrder(workOrder, dto);
        workOrder.Description = dto.Description.Trim();
        workOrder.ActualEnd = now;
        workOrder.Status = "Resolved";

        await using var transaction = await _db.Database.BeginTransactionAsync();
        List<Attachment> attachments = [];
        try
        {
            await ReplaceMaterials(workOrder, dto.Materials);
            attachments = await _files.SaveAsync(dto.Photos, assignment.RequestId, User.GetUserId(), "Repair");
            _db.Attachment.AddRange(attachments);
            assignment.Request.StatusId = (int)RequestsStatusENUM.Resolved;
            assignment.Request.ClosedAt = now;
            assignment.Request.UpdatedAt = now;
            assignment.IsActive = false;
            _db.RequestStatusHistory.Add(new RequestStatusHistory { RequestId = assignment.RequestId, PreviousStatusId = (int)RequestsStatusENUM.InProgress, NewStatusId = (int)RequestsStatusENUM.Resolved, ChangedById = User.GetUserId(), Note = "Repair completed", ChangedAt = now });
            await _access.NotifyAsync(assignment.Request.CreatedById, assignment.RequestId, "RequestResolved", "Repair completed", $"RN-{assignment.RequestId:000000} is complete and ready for your rating.");
            await _db.SaveChangesAsync();
            await transaction.CommitAsync();
            return NoContent();
        }
        catch (DbUpdateConcurrencyException)
        {
            await transaction.RollbackAsync();
            _files.Delete(attachments);
            return Conflict(new ProblemDetails { Title = "Request changed", Detail = "Refresh before retrying the transition." });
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

    private Task<RequestAssignemnt?> OwnAssignment(int id)
    {
        var userId = User.GetUserId();
        return _db.RequestAssignemnt.Include(a => a.Request).ThenInclude(r => r.Building).Include(a => a.Worker)
            .SingleOrDefaultAsync(a => a.Id == id && a.Worker.UserId == userId);
    }

    private BadRequestObjectResult? ValidateWorkOrder(UpdateWorkOrderDto dto)
    {
        if (dto.PlannedStart.HasValue && dto.PlannedEnd.HasValue && dto.PlannedEnd <= dto.PlannedStart)
            return BadRequest(new ProblemDetails { Title = "Invalid planned duration", Detail = "Planned end must be after planned start." });
        if (dto.Materials.Count > 100)
            return BadRequest(new ProblemDetails { Title = "Too many materials", Detail = "A work order can contain at most 100 material lines." });
        if (dto.Materials.Any(m => m.Quantity <= 0 || m.Quantity > 1_000_000 || (m.UnitPrice.HasValue && (m.UnitPrice.Value < 0 || m.UnitPrice.Value > 1_000_000)) || string.IsNullOrWhiteSpace(m.Name) || string.IsNullOrWhiteSpace(m.Unit)))
            return BadRequest(new ProblemDetails { Title = "Invalid material", Detail = "Names and units are required; quantities must be positive and quantities/unit costs cannot exceed 1,000,000." });
        return null;
    }

    private static void ApplyWorkOrder(WorkOrder workOrder, UpdateWorkOrderDto dto)
    {
        if (dto.PlannedStart.HasValue) workOrder.PlannedStart = dto.PlannedStart;
        if (dto.PlannedEnd.HasValue) workOrder.PlannedEnd = dto.PlannedEnd;
        workOrder.Description = dto.Description?.Trim();
        workOrder.ContractorNotes = dto.ContractorNotes?.Trim();
        workOrder.TotalCost = dto.Materials.Sum(m => m.Quantity * (m.UnitPrice ?? 0));
    }

    private async Task ReplaceMaterials(WorkOrder workOrder, List<MaterialDto> materials)
    {
        var existing = await _db.MaterialUsed.Where(m => m.WorkOrderId == workOrder.Id).ToListAsync();
        _db.MaterialUsed.RemoveRange(existing);
        _db.MaterialUsed.AddRange(materials.Select(m => new MaterialUsed { WorkOrderId = workOrder.Id, Name = m.Name.Trim(), Quantity = m.Quantity, Unit = m.Unit.Trim(), UnitPrice = m.UnitPrice, TotalPrice = m.Quantity * (m.UnitPrice ?? 0) }));
    }
}
