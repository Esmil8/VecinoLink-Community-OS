using FluentValidation;
using CommunityManager.Application.DTOs.Activity;

namespace CommunityManager.Application.Validators
{
    public class CreateActivityValidator : AbstractValidator<ActivityCreateDTO>
    {
        public CreateActivityValidator()
        {
            RuleFor(x => x.Title).NotEmpty().WithMessage("Title is required")
            .MaximumLength(100).WithMessage("Title cannot exceed 100 characters")
            .MinimumLength(3).WithMessage("Title must be at least 3 characters long");
            
            RuleFor(x => x.Description).NotEmpty().WithMessage("Description is required")
            .MaximumLength(1000).WithMessage("Description cannot exceed 1000 characters")
            .MinimumLength(10).WithMessage("Description must be at least 10 characters long");
            
            RuleFor(x => x.ScheduledDate).NotEmpty().WithMessage("ScheduledDate is required")
            .GreaterThanOrEqualTo(DateTime.Today).WithMessage("ScheduledDate must be today or a future date");
            RuleFor(x => x.ActivityTypeId).NotEmpty().WithMessage("ActivityTypeId is required");
        }
    }
}