using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using RecruitmentPortal.Domain.Entities;
using RecruitmentPortal.Domain.Enums;
using RecruitmentPortal.Persistence.Interfaces;

namespace RecruitmentPortal.API.Services
{
    public class JobService : IJobService
    {
        private readonly IUnitOfWork _uow;
        public JobService(IUnitOfWork uow) => _uow = uow;

        public async Task<Job> CreateAsync(Job job)
        {
            job.JobId = Guid.NewGuid();
            job.Status = JobStatus.Open;
            job.CreatedDate = DateTime.UtcNow;
            await _uow.Jobs.AddAsync(job);
            await _uow.CompleteAsync();
            return job;
        }

        public async Task<IEnumerable<Job>> GetAllAsync() => await _uow.Jobs.GetAllAsync();

        public async Task<Job> GetByIdAsync(Guid id) => await _uow.Jobs.GetByIdAsync(id);

        public async Task CloseAsync(Guid id)
        {
            var job = await _uow.Jobs.GetByIdAsync(id);
            if (job == null) throw new InvalidOperationException("Job not found");
            job.Status = JobStatus.Closed;
            _uow.Jobs.Update(job);
            await _uow.CompleteAsync();
        }
    }
}
