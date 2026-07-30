using MediatR;
using System;

namespace RecruitmentPortal.API.CQRS.Jobs
{
    public record CloseJobCommand(Guid JobId) : IRequest;
}
