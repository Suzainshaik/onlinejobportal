using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using RecruitmentPortal.API.Profiles;
using RecruitmentPortal.Persistence.Interfaces;

namespace RecruitmentPortal.API.CQRS.Applications
{
    public class ApplyJobHandler : IRequestHandler<ApplyJobCommand, ApplicationDto>
    {
        private readonly IUnitOfWork _uow;

        public ApplyJobHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<ApplicationDto> Handle(ApplyJobCommand request, CancellationToken cancellationToken)
        {
            var model = new Domain.Entities.Application
            {
                ApplicationId = Guid.NewGuid(),
                JobId = request.Application.JobId,
                CandidateId = request.Application.CandidateId,
                AppliedOn = DateTime.UtcNow,
                Status = request.Application.Status ?? "Pending",
                ResumeSnapshot = request.Application.ResumeSnapshot ?? string.Empty,
                ResumePath = request.Application.ResumePath ?? string.Empty,
                Notes = request.Application.Notes ?? string.Empty
            };

            await _uow.Applications.AddAsync(model);
            await _uow.CompleteAsync();
            return new ApplicationDto(model.ApplicationId, model.JobId, model.CandidateId, model.Status, model.ResumeSnapshot, model.ResumePath, model.Notes);
        }
    }
}
