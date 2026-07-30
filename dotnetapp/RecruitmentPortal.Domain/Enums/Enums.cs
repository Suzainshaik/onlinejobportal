namespace RecruitmentPortal.Domain.Enums
{
    public static class Roles
    {
        public const string SuperAdmin = "SuperAdmin";
        public const string Recruiter = "Recruiter";
        public const string Candidate = "Candidate";
    }

    public static class JobStatus
    {
        public const string Open = "Open";
        public const string Closed = "Closed";
    }

    public static class ApplicationStatus
    {
        public const string Pending = "Pending";
        public const string Reviewed = "Reviewed";
        public const string InterviewScheduled = "InterviewScheduled";
        public const string Offered = "Offered";
        public const string Hired = "Hired";
        public const string Rejected = "Rejected";
    }

    public static class RecruiterApprovalStatus
    {
        public const string Pending = "Pending";
        public const string Approved = "Approved";
        public const string Rejected = "Rejected";
    }

    public static class InterviewStatus
    {
        public const string Scheduled = "Scheduled";
        public const string Completed = "Completed";
        public const string Cancelled = "Cancelled";
    }
}
