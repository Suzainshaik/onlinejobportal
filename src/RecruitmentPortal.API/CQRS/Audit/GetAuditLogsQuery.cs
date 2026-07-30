using MediatR;
using System.Collections.Generic;

namespace RecruitmentPortal.API.CQRS.Audit
{
    public record GetAuditLogsQuery() : IRequest<IEnumerable<RecruitmentPortal.Domain.Entities.AuditLog>>;
}
