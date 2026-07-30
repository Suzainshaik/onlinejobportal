using System.Text.Json;
using Microsoft.AspNetCore.Http;
using RecruitmentPortal.Persistence;
using RecruitmentPortal.Domain.Entities;

namespace RecruitmentPortal.API.Middleware
{
    public class AuditMiddleware
    {
        private readonly RequestDelegate _next;

        public AuditMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, ApplicationDbContext db)
        {
            // Minimal audit: log method and path
            var audit = new AuditLog
            {
                AuditLogId = Guid.NewGuid(),
                UserId = context.User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value is string v && Guid.TryParse(v, out var uid) ? uid : (Guid?)null,
                Action = context.Request.Method,
                EntityName = context.Request.Path,
                EntityId = null,
                OldValues = null,
                NewValues = null,
                Timestamp = DateTime.UtcNow
            };
            db.AuditLogs.Add(audit);
            await db.SaveChangesAsync();

            await _next(context);
        }
    }
}
