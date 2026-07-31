using System.Threading;
using System.Threading.Tasks;
using MediatR;
using RecruitmentPortal.API.Profiles;
using RecruitmentPortal.Persistence.Interfaces;

namespace RecruitmentPortal.API.CQRS.Jobs
{
    public class UpdateJobHandler : IRequestHandler<UpdateJobCommand, JobDto>
    {
        private readonly IUnitOfWork _uow;

        public UpdateJobHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<JobDto> Handle(UpdateJobCommand request, CancellationToken cancellationToken)
        {
            var job = await _uow.Jobs.GetByIdAsync(request.Job.JobId);
            if (job == null) return null;

            job.Title = request.Job.Title;
            job.Description = request.Job.Description;
            job.Location = request.Job.Location;
            job.EmploymentType = request.Job.EmploymentType;
            job.Status = request.Job.Status;
            job.RecruiterId = request.Job.RecruiterId;

            _uow.Jobs.Update(job);
            await _uow.CompleteAsync();

            return new JobDto(job.JobId, job.RecruiterId, job.Title, job.Description, job.Status, job.Location, job.EmploymentType);
        }
    }
}
