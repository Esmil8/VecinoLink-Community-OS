using FluentValidation;
using CommunityManager.Application.DTOs.PhoneType;

namespace CommunityManager.Application.Validators.PhoneType
{
    public class CreatePhoneTypeValidator : AbstractValidator<PhoneTypeCreateDTO>
    {
        public CreatePhoneTypeValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Name is required")
            .MaximumLength(100).WithMessage("Name cannot exceed 100 characters")
            .MinimumLength(3).WithMessage("Name must be at least 3 characters long");
        }
    }
}
