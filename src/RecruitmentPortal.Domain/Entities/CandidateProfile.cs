using System;

namespace RecruitmentPortal.Domain.Entities
{
    public class CandidateProfile
    {
        public Guid CandidateProfileId { get; set; }
        public Guid UserId { get; set; }
        public string Skills { get; set; }
        public decimal ExperienceYears { get; set; }
        public string CurrentCompany { get; set; }
        public string ResumePath { get; set; }
        public string LinkedInUrl { get; set; }
        public string GithubUrl { get; set; }
        public string PortfolioUrl { get; set; }
    }
}
