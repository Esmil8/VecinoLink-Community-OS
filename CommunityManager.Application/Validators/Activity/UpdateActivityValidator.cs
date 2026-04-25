using FluentValidation;
using CommunityManager.Application.DTOs.Activity;

namespace CommunityManager.Application.Validators.Activity
{
    public class UpdateActivityValidator : AbstractValidator<ActivityUpdateDTO>
    {
        public UpdateActivityValidator()
        {
            
            RuleFor( x => x.Title).MinimumLength(3).WithMessage("Title must be at least 3 characters long")
        .MaximumLength(100).WithMessage("Title cannot exceed 100 characters");

        RuleFor( x => x.Description).MinimumLength(10).WithMessage("Description must be at least 10 characters long")
        .MaximumLength(1000).WithMessage("Description cannot exceed 1000 characters");

        RuleFor( x => x.ScheduledDate).GreaterThan(x => DateTime.Now).WithMessage("ScheduledDate must be greater than current date");
        
        RuleFor(x => x.ActivityTypeId).NotEmpty().WithMessage("ActivityTypeId is required");
        }
    }
}