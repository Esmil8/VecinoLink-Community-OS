
using CommunityManager.Application.DTOs.ActivityType;
using FluentValidation;

namespace CommunityManager.Application.Validators.ActivityType
{
    public class CreateActivityValidator : AbstractValidator<ActivityTypeCreateDTO>
    {
        public CreateActivityValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Name is required")
            .MaximumLength(100).WithMessage("Name cannot exceed 100 characters")
            .MinimumLength(3).WithMessage("Name must be at least 3 characters long");

            RuleFor(x => x.Description).NotEmpty().WithMessage("Description is required")
            .MaximumLength(1000).WithMessage("Description cannot exceed 1000 characters")
            .MinimumLength(10).WithMessage("Description must be at least 10 characters long");
        }
    }
    
}