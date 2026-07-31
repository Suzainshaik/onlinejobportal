using System.Threading;
using System.Threading.Tasks;
using MediatR;
using RecruitmentPortal.API.Profiles;
using RecruitmentPortal.Persistence.Interfaces;

namespace RecruitmentPortal.API.CQRS.Applications
{
    public class GetApplicationByIdHandler : IRequestHandler<GetApplicationByIdQuery, ApplicationDto>
    {
        private readonly IUnitOfWork _uow;
        public GetApplicationByIdHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<ApplicationDto> Handle(GetApplicationByIdQuery request, CancellationToken cancellationToken)
        {
            var app = await _uow.Applications.GetByIdAsync(request.ApplicationId);
            if (app == null) return null;
            return new ApplicationDto(app.ApplicationId, app.JobId, app.CandidateId, app.Status, app.ResumeSnapshot, app.ResumePath, app.Notes);
        }
    }
}
