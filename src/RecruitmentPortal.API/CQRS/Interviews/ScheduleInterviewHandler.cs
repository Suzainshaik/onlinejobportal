using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using RecruitmentPortal.Persistence.Interfaces;
using RecruitmentPortal.Domain.Entities;

namespace RecruitmentPortal.API.CQRS.Interviews
{
    public class ScheduleInterviewHandler : IRequestHandler<ScheduleInterviewCommand, RecruitmentPortal.API.Profiles.ApplicationDto>
    {
        private readonly IUnitOfWork _uow;
        public ScheduleInterviewHandler(IUnitOfWork uow) => _uow = uow;

        public async Task<RecruitmentPortal.API.Profiles.ApplicationDto> Handle(ScheduleInterviewCommand request, CancellationToken cancellationToken)
        {
            var interview = new Interview
            {
                InterviewId = Guid.NewGuid(),
                ApplicationId = request.Application.ApplicationId,
                ScheduledDate = request.ScheduledDate,
                InterviewType = request.InterviewType,
                MeetingLink = request.MeetingLink,
                InterviewStatus = "Scheduled"
            };

            await _uow.Interviews.AddAsync(interview);
            await _uow.CompleteAsync();

            return request.Application;
        }
    }
}
