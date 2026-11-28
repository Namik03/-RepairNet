using Microsoft.EntityFrameworkCore;
using RepairNet.API.Context;
using RepairNet.API.Models;
using RepairNet.API.Security;
using System.Security.Claims;

namespace RepairNet.API.Services;

public sealed class RequestAccessService
{
    private readonly MyDbContext _db;
    public RequestAccessService(MyDbContext db) => _db = db;

    public IQueryable<MaintenanceRequest> Scope(IQueryable<MaintenanceRequest> query, ClaimsPrincipal principal)
    {
        var userId = principal.GetUserId();
        if (principal.IsInRole(RoleNames.Administrator)) return query;
        if (principal.IsInRole(RoleNames.Manager)) return query.Where(r => r.Building.ManagerId == userId);
        if (principal.IsInRole(RoleNames.Contractor))
            return query.Where(r => _db.RequestAssignemnt.Any(a => a.RequestId == r.Id && a.Worker.UserId == userId && (a.IsActive || a.AcceptedAt != null)));
        return query.Where(r => r.CreatedById == userId);
    }

    public Task<bool> CanAccessAsync(int requestId, ClaimsPrincipal principal) =>
        Scope(_db.MaintenanceRequest.AsNoTracking(), principal).AnyAsync(r => r.Id == requestId);

    public async Task NotifyAsync(int recipientId, int requestId, string type, string title, string message)
    {
        _db.Notification.Add(new Notification
        {
            RecipientId = recipientId, RequestId = requestId, Type = type, Title = title,
            Message = message, CreatedAt = DateTime.UtcNow
        });
        await Task.CompletedTask;
    }
}
