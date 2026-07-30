using MediatR;
using RecruitmentPortal.API.Profiles;
using System;

namespace RecruitmentPortal.API.CQRS.Jobs
{
    public record CreateJobCommand(JobDto Job) : IRequest<JobDto>;
}
