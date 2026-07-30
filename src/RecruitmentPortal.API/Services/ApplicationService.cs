using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RecruitmentPortal.Domain.Entities;
using RecruitmentPortal.Domain.Enums;
using RecruitmentPortal.Persistence.Interfaces;

namespace RecruitmentPortal.API.Services
{
    public class ApplicationService : IApplicationService
    {
        private readonly IUnitOfWork _uow;
        public ApplicationService(IUnitOfWork uow) => _uow = uow;

        public async Task<Domain.Entities.Application> ApplyAsync(Domain.Entities.Application application)
        {
            var job = await _uow.Jobs.GetByIdAsync(application.JobId);
            if (job == null) throw new InvalidOperationException("Job not found");
            if (job.Status == JobStatus.Closed) throw new InvalidOperationException("Job is closed");

            var existing = (await _uow.Applications.GetAllAsync()).FirstOrDefault(a => a.JobId == application.JobId && a.CandidateId == application.CandidateId);
            if (existing != null) throw new InvalidOperationException("Already applied");

            application.ApplicationId = Guid.NewGuid();
            application.AppliedOn = DateTime.UtcNow;
            application.Status = ApplicationStatus.Pending;
            await _uow.Applications.AddAsync(application);
            await _uow.CompleteAsync();
            return application;
        }

        public async Task<Domain.Entities.Application> GetByIdAsync(Guid id) => await _uow.Applications.GetByIdAsync(id);

        public async Task<IEnumerable<Domain.Entities.Application>> GetForCandidateAsync(Guid candidateId)
        {
            return (await _uow.Applications.GetAllAsync()).Where(a => a.CandidateId == candidateId);
        }
    }
}
