using MediatR;
using RecruitmentPortal.API.Models;
using RecruitmentPortal.API.Profiles;
using System;

namespace RecruitmentPortal.API.CQRS.Jobs
{
    public record GetJobByIdQuery(Guid JobId) : IRequest<JobDto>;
}
