using System.Threading;
using System.Threading.Tasks;
using MediatR;
using RecruitmentPortal.API.Profiles;
using RecruitmentPortal.Persistence.Interfaces;

namespace RecruitmentPortal.API.CQRS.Jobs
{
    public class GetJobByIdHandler : IRequestHandler<GetJobByIdQuery, JobDto>
    {
        private readonly IUnitOfWork _uow;

        public GetJobByIdHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<JobDto> Handle(GetJobByIdQuery request, CancellationToken cancellationToken)
        {
            var job = await _uow.Jobs.GetByIdAsync(request.JobId);
            if (job == null) return null;
            return new JobDto(job.JobId, job.RecruiterId, job.Title, job.Description, job.Status, job.Location, job.EmploymentType);
        }
    }
}
