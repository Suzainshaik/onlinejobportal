using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RecruitmentPortal.Domain.Entities;
using RecruitmentPortal.Persistence.Interfaces;

namespace RecruitmentPortal.API.Services
{
    public class InterviewService : IInterviewService
    {
        private readonly IUnitOfWork _uow;
        public InterviewService(IUnitOfWork uow) => _uow = uow;

        public async Task<Interview> ScheduleAsync(Interview interview)
        {
            interview.InterviewId = Guid.NewGuid();
            await _uow.Applications.GetByIdAsync(interview.ApplicationId); // ensure application exists
            await _uow.Interviews.AddAsync(interview);
            await _uow.CompleteAsync();
            return interview;
        }

        public async Task<Interview> GetByIdAsync(Guid id) => await _uow.Interviews.GetByIdAsync(id);

        public async Task<IEnumerable<Interview>> GetForRecruiterAsync(Guid recruiterId)
        {
            // naive: return all interviews where related job belongs to recruiter
            var apps = await _uow.Applications.GetAllAsync();
            var interviews = await _uow.Interviews.GetAllAsync();
            var jobs = await _uow.Jobs.GetAllAsync();
            var jobIds = jobs.Where(j => j.RecruiterId == recruiterId).Select(j => j.JobId).ToHashSet();
            var appIds = apps.Where(a => jobIds.Contains(a.JobId)).Select(a => a.ApplicationId).ToHashSet();
            return interviews.Where(i => appIds.Contains(i.ApplicationId));
        }
    }
}
