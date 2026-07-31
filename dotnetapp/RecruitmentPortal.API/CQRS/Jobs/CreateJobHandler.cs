using System.Threading;
using System.Threading.Tasks;
using MediatR;
using RecruitmentPortal.API.Profiles;
using RecruitmentPortal.Domain.Entities;
using RecruitmentPortal.Domain.Enums;
using RecruitmentPortal.Persistence.Interfaces;

namespace RecruitmentPortal.API.CQRS.Jobs
{
    public class CreateJobHandler : IRequestHandler<CreateJobCommand, JobDto>
    {
        private readonly IUnitOfWork _uow;

        public CreateJobHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<JobDto> Handle(CreateJobCommand request, CancellationToken cancellationToken)
        {
            var job = new Job
            {
                JobId = request.Job.JobId == Guid.Empty ? Guid.NewGuid() : request.Job.JobId,
                RecruiterId = request.Job.RecruiterId,
                Title = request.Job.Title,
                Description = request.Job.Description,
                SkillsRequired = string.Empty,
                ExperienceRequired = string.Empty,
                Location = request.Job.Location,
                EmploymentType = request.Job.EmploymentType,
                Status = request.Job.Status ?? JobStatus.Open,
                CreatedDate = System.DateTime.UtcNow
            };

            await _uow.Jobs.AddAsync(job);
            await _uow.CompleteAsync();
            return new JobDto(job.JobId, job.RecruiterId, job.Title, job.Description, job.Status, job.Location, job.EmploymentType);
        }
    }
}
