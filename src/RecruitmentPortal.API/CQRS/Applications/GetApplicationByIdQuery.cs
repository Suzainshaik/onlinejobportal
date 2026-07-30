using MediatR;
using System;
using RecruitmentPortal.API.Profiles;

namespace RecruitmentPortal.API.CQRS.Applications
{
    public record GetApplicationByIdQuery(Guid ApplicationId) : IRequest<ApplicationDto>;
}
