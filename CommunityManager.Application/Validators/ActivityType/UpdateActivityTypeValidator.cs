using CommunityManager.Application.DTOs.ActivityType;
using FluentValidation;

namespace CommunityManager.Application.Validators.ActivityType
{
    public class UpdateActivityValidator : AbstractValidator<ActivityTypeUpdateDTO>
    {
        public UpdateActivityValidator()
        {
            RuleFor(x => x.Name).MaximumLength(100).WithMessage("Name cannot exceed 100 characters")
            .MinimumLength(3).WithMessage("Name must be at least 3 characters long");

            RuleFor(x => x.Description).MaximumLength(1000).WithMessage("Description cannot exceed 1000 characters")
            .MinimumLength(10).WithMessage("Description must be at least 10 characters long");
        }
    }
}