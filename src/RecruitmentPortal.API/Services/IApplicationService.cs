using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using RecruitmentPortal.Domain.Entities;

namespace RecruitmentPortal.API.Services
{
    public interface IApplicationService
    {
        Task<Domain.Entities.Application> ApplyAsync(Domain.Entities.Application application);
        Task<Domain.Entities.Application> GetByIdAsync(Guid id);
        Task<IEnumerable<Domain.Entities.Application>> GetForCandidateAsync(Guid candidateId);
    }
}
