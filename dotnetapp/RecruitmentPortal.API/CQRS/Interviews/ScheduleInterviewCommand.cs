using MediatR;
using RecruitmentPortal.API.Profiles;
using System;

namespace RecruitmentPortal.API.CQRS.Interviews
{
    public record ScheduleInterviewCommand(RecruitmentPortal.API.Profiles.ApplicationDto Application, DateTime ScheduledDate, string InterviewType, string MeetingLink) : IRequest<RecruitmentPortal.API.Profiles.ApplicationDto>;
}
