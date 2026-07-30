using System.Threading;
using System.Threading.Tasks;
using MediatR;
using RecruitmentPortal.Persistence.Interfaces;

namespace RecruitmentPortal.API.CQRS.Jobs
{
    public class CloseJobHandler : IRequestHandler<CloseJobCommand>
    {
        private readonly IUnitOfWork _uow;
        public CloseJobHandler(IUnitOfWork uow) => _uow = uow;

        public async Task<Unit> Handle(CloseJobCommand request, CancellationToken cancellationToken)
        {
            var job = await _uow.Jobs.GetByIdAsync(request.JobId);
            if (job == null) throw new System.InvalidOperationException("Job not found");
            job.Status = "Closed";
            _uow.Jobs.Update(job);
            await _uow.CompleteAsync();
            return Unit.Value;
        }
    }
}
