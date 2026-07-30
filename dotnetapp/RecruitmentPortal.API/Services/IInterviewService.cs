using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using RecruitmentPortal.Domain.Entities;

namespace RecruitmentPortal.API.Services
{
    public interface IInterviewService
    {
        Task<Interview> ScheduleAsync(Interview interview);
        Task<Interview> GetByIdAsync(Guid id);
        Task<IEnumerable<Interview>> GetForRecruiterAsync(Guid recruiterId);
    }
}
