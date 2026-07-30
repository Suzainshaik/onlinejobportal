using System;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using MediatR;
using RecruitmentPortal.API.Profiles;
using RecruitmentPortal.Domain.Entities;
using RecruitmentPortal.Persistence.Interfaces;

namespace RecruitmentPortal.API.CQRS.Applications
{
    public class ApplyJobHandler : IRequestHandler<ApplyJobCommand, ApplicationDto>
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public ApplyJobHandler(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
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
                ResumeSnapshot = request.Application.ResumeSnapshot,
                ResumePath = request.Application.ResumePath
            };

            await _uow.Applications.AddAsync(model);
            await _uow.CompleteAsync();
            return _mapper.Map<ApplicationDto>(model);
        }
    }
}
