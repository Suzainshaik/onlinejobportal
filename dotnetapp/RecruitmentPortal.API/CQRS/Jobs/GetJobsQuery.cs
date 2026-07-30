using MediatR;
using System.Collections.Generic;
using RecruitmentPortal.API.Profiles;
using RecruitmentPortal.API.Models;

namespace RecruitmentPortal.API.CQRS.Jobs
{
    public record GetJobsQuery(int Page = 1, int PageSize = 10, string? Search = null, string? Status = null, string? Location = null, string? SortBy = null, string SortDir = "asc") : IRequest<PagedResult<JobDto>>;
}
