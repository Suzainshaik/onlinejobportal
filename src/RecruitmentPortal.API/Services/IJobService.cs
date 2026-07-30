using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using RecruitmentPortal.Domain.Entities;

namespace RecruitmentPortal.API.Services
{
    public interface IJobService
    {
        Task<IEnumerable<Job>> GetAllAsync();
        Task<Job> GetByIdAsync(Guid id);
        Task<Job> CreateAsync(Job job);
        Task CloseAsync(Guid id);
    }
}
