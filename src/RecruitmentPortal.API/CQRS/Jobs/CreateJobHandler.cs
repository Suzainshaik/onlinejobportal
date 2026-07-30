using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using MediatR;
using RecruitmentPortal.API.Profiles;
using RecruitmentPortal.Domain.Entities;
using RecruitmentPortal.Persistence.Interfaces;

namespace RecruitmentPortal.API.CQRS.Jobs
{
    public class CreateJobHandler : IRequestHandler<CreateJobCommand, JobDto>
    {
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _uow;

        public CreateJobHandler(IMapper mapper, IUnitOfWork uow)
        {
            _mapper = mapper;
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
                SkillsRequired = null,
                ExperienceRequired = null,
                Location = null,
                EmploymentType = null,
                Status = request.Job.Status ?? "Open",
                CreatedDate = System.DateTime.UtcNow
            };

            await _uow.Jobs.AddAsync(job);
            await _uow.CompleteAsync();
            return _mapper.Map<JobDto>(job);
        }
    }
}
