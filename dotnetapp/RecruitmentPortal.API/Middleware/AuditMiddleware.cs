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
            try
            {
                // Minimal audit: log method and path
                var audit = new AuditLog
                {
                    AuditLogId = Guid.NewGuid(),
                    UserId = context.User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value is string v && Guid.TryParse(v, out var uid) ? uid : (Guid?)null,
                    Action = context.Request.Method,
                    EntityName = context.Request.Path,
                    EntityId = string.Empty,
                    OldValues = string.Empty,
                    NewValues = string.Empty,
                    Timestamp = DateTime.UtcNow
                };

                db.AuditLogs.Add(audit);
                await db.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                // If DB isn't ready (missing tables) or any DB error occurs, skip auditing to avoid failing requests during startup.
                Serilog.Log.Warning(ex, "AuditMiddleware: could not write audit log, continuing without audit.");
            }

            await _next(context);
        }
    }
}
