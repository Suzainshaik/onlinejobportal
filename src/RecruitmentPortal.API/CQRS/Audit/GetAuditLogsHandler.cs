using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using RecruitmentPortal.Persistence.Interfaces;

namespace RecruitmentPortal.API.CQRS.Audit
{
    public class GetAuditLogsHandler : IRequestHandler<GetAuditLogsQuery, IEnumerable<RecruitmentPortal.Domain.Entities.AuditLog>>
    {
        private readonly IUnitOfWork _uow;
        public GetAuditLogsHandler(IUnitOfWork uow) => _uow = uow;

        public async Task<IEnumerable<RecruitmentPortal.Domain.Entities.AuditLog>> Handle(GetAuditLogsQuery request, CancellationToken cancellationToken)
        {
            return await _uow.AuditLogs.GetAllAsync();
        }
    }
}
