using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using RecruitmentPortal.API.Models;
using RecruitmentPortal.API.Profiles;
using RecruitmentPortal.Persistence.Interfaces;

namespace RecruitmentPortal.API.CQRS.Jobs
{
    public class GetJobsHandler : IRequestHandler<GetJobsQuery, PagedResult<JobDto>>
    {
        private readonly IUnitOfWork _uow;

        public GetJobsHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<PagedResult<JobDto>> Handle(GetJobsQuery request, CancellationToken cancellationToken)
        {
            var all = (await _uow.Jobs.GetAllAsync()).AsQueryable();

            if (!string.IsNullOrWhiteSpace(request.Search))
                all = all.Where(j => j.Title.Contains(request.Search) || j.Description.Contains(request.Search));
            if (!string.IsNullOrWhiteSpace(request.Status))
                all = all.Where(j => j.Status == request.Status);
            if (!string.IsNullOrWhiteSpace(request.Location))
                all = all.Where(j => j.Location.Contains(request.Location));

            var total = all.Count();

            // sorting
            if (!string.IsNullOrWhiteSpace(request.SortBy))
            {
                if (request.SortBy.ToLower() == "createddate")
                {
                    all = request.SortDir == "desc" ? all.OrderByDescending(j => j.CreatedDate) : all.OrderBy(j => j.CreatedDate);
                }
            }

            var skip = (request.Page - 1) * request.PageSize;
            var items = all.Skip(skip).Take(request.PageSize).ToList();
            var dtos = items.Select(j => new JobDto(j.JobId, j.RecruiterId, j.Title, j.Description, j.Status, j.Location, j.EmploymentType));

            return new PagedResult<JobDto>
            {
                Items = dtos,
                Page = request.Page,
                PageSize = request.PageSize,
                TotalCount = total
            };
        }
    }
}
