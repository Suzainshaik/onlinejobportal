using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using RecruitmentPortal.Persistence.Interfaces;

namespace RecruitmentPortal.API.CQRS.Dashboard
{
    public class GetAdminDashboardHandler : IRequestHandler<GetAdminDashboardQuery, object>
    {
        private readonly IUnitOfWork _uow;
        public GetAdminDashboardHandler(IUnitOfWork uow) => _uow = uow;

        public async Task<object> Handle(GetAdminDashboardQuery request, CancellationToken cancellationToken)
        {
            var users = await _uow.Users.GetAllAsync();
            var jobs = await _uow.Jobs.GetAllAsync();
            var applications = await _uow.Applications.GetAllAsync();

            return new
            {
                TotalUsers = users.Count(),
                TotalRecruiters = users.Count(u => u.Role == "Recruiter"),
                TotalCandidates = users.Count(u => u.Role == "Candidate"),
                ActiveJobs = jobs.Count(j => j.Status == "Open"),
                ClosedJobs = jobs.Count(j => j.Status == "Closed"),
                TotalApplications = applications.Count()
            };
        }
    }
}
