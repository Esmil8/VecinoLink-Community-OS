using FluentValidation;
using CommunityManager.Application.DTOs.Member;

namespace CommunityManager.Application.Validators.Member
{
    public class CreateMemberValidator : AbstractValidator<MemberCreateDTO>
    {
        public CreateMemberValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Name is required")
            .MaximumLength(100).WithMessage("Name cannot exceed 100 characters")
            .MinimumLength(2).WithMessage("Name must be at least 2 characters long");

            RuleFor(x => x.LastName).NotEmpty().WithMessage("LastName is required")
            .MaximumLength(100).WithMessage("LastName cannot exceed 100 characters")
            .MinimumLength(2).WithMessage("LastName must be at least 2 characters long");

            RuleFor(x => x.NationalId).NotEmpty().WithMessage("NationalId is required")
            .MaximumLength(20).WithMessage("NationalId cannot exceed 20 characters");

            RuleFor(x => x.Email).NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Email must be a valid email address")
            .MaximumLength(100).WithMessage("Email cannot exceed 100 characters");

            RuleFor(x => x.Address).NotEmpty().WithMessage("Address is required")
            .MaximumLength(200).WithMessage("Address cannot exceed 200 characters");

            RuleFor(x => x.RoleId).NotEmpty().WithMessage("RoleId is required");
        }
    }
}
