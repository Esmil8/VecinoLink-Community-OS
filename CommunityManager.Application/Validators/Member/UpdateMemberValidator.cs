using FluentValidation;
using CommunityManager.Application.DTOs.Member;

namespace CommunityManager.Application.Validators.Member
{
    public class UpdateMemberValidator : AbstractValidator<MemberUpdateDTO>
    {
        public UpdateMemberValidator()
        {
            RuleFor(x => x.Name).MaximumLength(100).WithMessage("Name cannot exceed 100 characters")
            .MinimumLength(2).WithMessage("Name must be at least 2 characters long");

            RuleFor(x => x.LastName).MaximumLength(100).WithMessage("LastName cannot exceed 100 characters")
            .MinimumLength(2).WithMessage("LastName must be at least 2 characters long");

            RuleFor(x => x.NationalId).MaximumLength(20).WithMessage("NationalId cannot exceed 20 characters");

            RuleFor(x => x.Email).EmailAddress().WithMessage("Email must be a valid email address")
            .MaximumLength(100).WithMessage("Email cannot exceed 100 characters");

            RuleFor(x => x.Address).MaximumLength(200).WithMessage("Address cannot exceed 200 characters");

            RuleFor(x => x.RoleId).NotEmpty().WithMessage("RoleId is required");
        }
    }
}
