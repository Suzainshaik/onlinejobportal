using System;

namespace RecruitmentPortal.Domain.Entities
{
    public class Job
    {
        public Guid JobId { get; set; }
        public Guid RecruiterId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string? SkillsRequired { get; set; }
        public string? ExperienceRequired { get; set; }
        public decimal? SalaryMin { get; set; }
        public decimal? SalaryMax { get; set; }
        public string? Location { get; set; }
        public string? EmploymentType { get; set; }
        public string? Status { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime? ExpiryDate { get; set; }
    }
}
