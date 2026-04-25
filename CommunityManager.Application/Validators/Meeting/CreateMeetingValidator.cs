using FluentValidation;
using CommunityManager.Application.DTOs.Meeting;

namespace CommunityManager.Application.Validators.Meeting
{
    public class CreateMeetingValidator : AbstractValidator<MeetingCreateDTO>
    {
        public CreateMeetingValidator()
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

            RuleFor(x => x.Location).NotEmpty().WithMessage("Location is required")
            .MaximumLength(200).WithMessage("Location cannot exceed 200 characters");
        }
    }
}
