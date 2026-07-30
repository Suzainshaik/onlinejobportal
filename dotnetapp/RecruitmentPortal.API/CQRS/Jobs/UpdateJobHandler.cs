using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using MediatR;
using RecruitmentPortal.API.Profiles;
using RecruitmentPortal.Persistence.Interfaces;

namespace RecruitmentPortal.API.CQRS.Jobs
{
    public class UpdateJobHandler : IRequestHandler<UpdateJobCommand, JobDto>
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public UpdateJobHandler(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<JobDto> Handle(UpdateJobCommand request, CancellationToken cancellationToken)
        {
            var job = await _uow.Jobs.GetByIdAsync(request.Job.JobId);
            if (job == null) return null;

            job.Title = request.Job.Title;
            job.Description = request.Job.Description;
            job.Status = request.Job.Status;
            job.RecruiterId = request.Job.RecruiterId;

            _uow.Jobs.Update(job);
            await _uow.CompleteAsync();

            return _mapper.Map<JobDto>(job);
        }
    }
}
