using FluentValidation;
using CommunityManager.Application.DTOs.Status;

namespace CommunityManager.Application.Validators.Status
{
    public class UpdateStatusValidator : AbstractValidator<StatusUpdateDTO>
    {
        public UpdateStatusValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Name is required")
            .MaximumLength(100).WithMessage("Name cannot exceed 100 characters")
            .MinimumLength(3).WithMessage("Name must be at least 3 characters long");
        }
    }
}
