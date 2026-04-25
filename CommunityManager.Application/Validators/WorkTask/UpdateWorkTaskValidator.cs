using FluentValidation;
using CommunityManager.Application.DTOs.WorkTask;

namespace CommunityManager.Application.Validators.WorkTask
{
    public class UpdateWorkTaskValidator : AbstractValidator<WorkTaskUpdateDTO>
    {
        public UpdateWorkTaskValidator()
        {
            RuleFor(x => x.Title).MinimumLength(3).When(x => !string.IsNullOrEmpty(x.Title));
            RuleFor(x => x.Description).MinimumLength(10).When(x => !string.IsNullOrEmpty(x.Description));
            RuleFor(x => x.ScheduledDate).GreaterThan(DateTime.Now).When(x => x.ScheduledDate > DateTime.MinValue);
            RuleFor(x => x.StatusId).NotEmpty().WithMessage("StatusId is required if updating status");
        }
    }
}
