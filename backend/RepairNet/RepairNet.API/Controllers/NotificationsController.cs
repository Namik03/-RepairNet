using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RepairNet.API.Context;
using RepairNet.API.Dtos;
using RepairNet.API.Security;

namespace RepairNet.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NotificationsController : ControllerBase
{
    private readonly MyDbContext _db;
    public NotificationsController(MyDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<NotificationDto>>> GetAll([FromQuery] bool unreadOnly = false)
    {
        var userId = User.GetUserId();
        var query = _db.Notification.AsNoTracking().Where(n => n.RecipientId == userId);
        if (unreadOnly) query = query.Where(n => !n.IsRead);
        return Ok(await query.OrderByDescending(n => n.CreatedAt).Take(100).Select(n => new NotificationDto { Id = n.Id, RequestId = n.RequestId, Type = n.Type, Title = n.Title, Message = n.Message, IsRead = n.IsRead, CreatedAt = n.CreatedAt }).ToListAsync());
    }

    [HttpGet("unread-count")]
    public async Task<IActionResult> UnreadCount() => Ok(new { count = await _db.Notification.CountAsync(n => n.RecipientId == User.GetUserId() && !n.IsRead) });

    [HttpPut("{id:int}/read")]
    public async Task<IActionResult> MarkRead(int id)
    {
        var notification = await _db.Notification.SingleOrDefaultAsync(n => n.Id == id && n.RecipientId == User.GetUserId());
        if (notification is null) return NotFound();
        if (!notification.IsRead) { notification.IsRead = true; notification.ReadAt = DateTime.UtcNow; await _db.SaveChangesAsync(); }
        return NoContent();
    }

    [HttpPut("read-all")]
    public async Task<IActionResult> MarkAllRead()
    {
        var notifications = await _db.Notification.Where(n => n.RecipientId == User.GetUserId() && !n.IsRead).ToListAsync();
        var now = DateTime.UtcNow;
        foreach (var notification in notifications) { notification.IsRead = true; notification.ReadAt = now; }
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
