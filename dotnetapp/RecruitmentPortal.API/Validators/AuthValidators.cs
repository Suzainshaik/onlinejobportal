using FluentValidation;
using RecruitmentPortal.API.Controllers;
using RecruitmentPortal.Domain.Enums;

namespace RecruitmentPortal.API.Validators
{
    public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
    {
        public RegisterRequestValidator()
        {
            RuleFor(x => x.Username).NotEmpty().MinimumLength(3);
            RuleFor(x => x.Email).NotEmpty().EmailAddress();
            RuleFor(x => x.Password).NotEmpty().MinimumLength(6);
            RuleFor(x => x.FirstName).NotEmpty();
            RuleFor(x => x.LastName).NotEmpty();
            RuleFor(x => x.Role)
                .Must(role => string.IsNullOrWhiteSpace(role) || role == Roles.Candidate || role == Roles.Recruiter || role == Roles.SuperAdmin)
                .WithMessage("Role must be Candidate, Recruiter, or SuperAdmin when provided.");
        }
    }

    public class LoginRequestValidator : AbstractValidator<LoginRequest>
    {
        public LoginRequestValidator()
        {
            RuleFor(x => x.Username).NotEmpty();
            RuleFor(x => x.Password).NotEmpty();
        }
    }
}
