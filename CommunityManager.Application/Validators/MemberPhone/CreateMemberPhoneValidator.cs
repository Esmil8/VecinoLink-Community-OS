using FluentValidation;
using CommunityManager.Application.DTOs.MemberPhone;

namespace CommunityManager.Application.Validators.MemberPhone
{
    public class CreateMemberPhoneValidator : AbstractValidator<MemberPhoneCreateDTO>
    {
        public CreateMemberPhoneValidator()
        {
            RuleFor(x => x.MemberId).NotEmpty().WithMessage("MemberId is required");

            RuleFor(x => x.PhoneTypeId).NotEmpty().WithMessage("PhoneTypeId is required");

            RuleFor(x => x.PhoneNumber).NotEmpty().WithMessage("PhoneNumber is required")
            .MaximumLength(20).WithMessage("PhoneNumber cannot exceed 20 characters")
            .MinimumLength(7).WithMessage("PhoneNumber must be at least 7 characters long");
        }
    }
}
