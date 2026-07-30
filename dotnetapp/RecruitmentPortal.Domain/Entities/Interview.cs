using System;

namespace RecruitmentPortal.Domain.Entities
{
    public class Interview
    {
        public Guid InterviewId { get; set; }
        public Guid ApplicationId { get; set; }
        public DateTime ScheduledDate { get; set; }
        public string InterviewType { get; set; }
        public string MeetingLink { get; set; }
        public string InterviewStatus { get; set; }
        public string Remarks { get; set; }
    }
}
