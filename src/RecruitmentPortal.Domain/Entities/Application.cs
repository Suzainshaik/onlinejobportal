using System;

namespace RecruitmentPortal.Domain.Entities
{
    public class Application
    {
        public Guid ApplicationId { get; set; }
        public Guid JobId { get; set; }
        public Guid CandidateId { get; set; }
        public DateTime AppliedOn { get; set; } = DateTime.UtcNow;
        public string Status { get; set; }
        public string ResumeSnapshot { get; set; }
        public string ResumePath { get; set; }
        public string Notes { get; set; }
    }
}
