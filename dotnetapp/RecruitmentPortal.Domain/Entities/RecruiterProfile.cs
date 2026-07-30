using System;

namespace RecruitmentPortal.Domain.Entities
{
    public class RecruiterProfile
    {
        public Guid RecruiterProfileId { get; set; }
        public Guid UserId { get; set; }
        public string CompanyName { get; set; }
        public string CompanyWebsite { get; set; }
        public string Designation { get; set; }
        public string ApprovalStatus { get; set; }
    }
}
