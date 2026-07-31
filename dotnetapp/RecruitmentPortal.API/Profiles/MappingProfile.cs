using AutoMapper;
using RecruitmentPortal.Domain.Entities;

namespace RecruitmentPortal.API.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<User, UserDto>();
            CreateMap<Job, JobDto>();
            CreateMap<JobDto, Job>();
            CreateMap<Domain.Entities.Application, ApplicationDto>();
        }
    }

    public record UserDto(Guid UserId, string Username, string Email, string Role, bool IsActive);
    public record JobDto(Guid JobId, Guid RecruiterId, string Title, string Description, string? Status, string? Location, string? EmploymentType);
    public record ApplicationDto(Guid ApplicationId, Guid JobId, Guid CandidateId, string Status, string? ResumeSnapshot = null, string? ResumePath = null, string? Notes = null);
}
