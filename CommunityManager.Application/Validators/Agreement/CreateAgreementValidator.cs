using FluentValidation;
using CommunityManager.Application.DTOs.Agreement;

namespace CommunityManager.Application.Validators.Agreement
{
    public class CreateAgreementValidator : AbstractValidator<AgreementCreateDTO>
    {
        public CreateAgreementValidator()
        {
            RuleFor(x => x.MeetingId).NotEmpty().WithMessage("MeetingId is required");

            RuleFor(x => x.Description).NotEmpty().WithMessage("Description is required")
            .MaximumLength(1000).WithMessage("Description cannot exceed 1000 characters")
            .MinimumLength(10).WithMessage("Description must be at least 10 characters long");
        }
    }
}
