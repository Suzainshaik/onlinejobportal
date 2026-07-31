using FluentValidation;
using RecruitmentPortal.API.Profiles;

namespace RecruitmentPortal.API.Validators
{
    public class JobDtoValidator : AbstractValidator<JobDto>
    {
        public JobDtoValidator()
        {
            RuleFor(x => x.Title).NotEmpty().WithMessage("Title is required").MaximumLength(200);
            RuleFor(x => x.Description).NotEmpty().WithMessage("Description is required").MaximumLength(5000);
            RuleFor(x => x.Status).NotEmpty().When(x => x.Status != null);
        }
    }
}
