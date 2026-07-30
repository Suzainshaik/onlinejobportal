using MediatR;
using RecruitmentPortal.API.Profiles;

namespace RecruitmentPortal.API.CQRS.Jobs
{
    public record UpdateJobCommand(JobDto Job) : IRequest<JobDto>;
}
