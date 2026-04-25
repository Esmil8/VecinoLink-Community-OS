using FluentValidation;
using CommunityManager.Application.DTOs.WorkTask;

namespace CommunityManager.Application.Validators.WorkTask
{
    public class CreateWorkTaskValidator : AbstractValidator<WorkTaskCreateDTO>
    {
        public CreateWorkTaskValidator()
        {
            RuleFor(x => x.Title).NotEmpty().WithMessage("Title is required")
            .MaximumLength(100).WithMessage("Title cannot exceed 100 characters")
            .MinimumLength(3).WithMessage("Title must be at least 3 characters long");

            RuleFor(x => x.Description).NotEmpty().WithMessage("Description is required")
            .MaximumLength(1000).WithMessage("Description cannot exceed 1000 characters")
            .MinimumLength(10).WithMessage("Description must be at least 10 characters long");

            RuleFor(x => x.ScheduledDate).NotEmpty().WithMessage("ScheduledDate is required")
            .GreaterThan(x => DateTime.Now).WithMessage("ScheduledDate must be greater than current date");

            RuleFor(x => x.ActivityTypeId).NotEmpty().WithMessage("ActivityTypeId is required");

            RuleFor(x => x.AssigneeId).NotEmpty().WithMessage("AssigneeId is required");

            RuleFor(x => x.StatusId).NotEmpty().WithMessage("StatusId is required");
        }
    }
}
