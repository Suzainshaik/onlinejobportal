using MediatR;
using RecruitmentPortal.API.Profiles;
using System;

namespace RecruitmentPortal.API.CQRS.Applications
{
    public record ApplyJobCommand(ApplicationDto Application) : IRequest<ApplicationDto>;
}
