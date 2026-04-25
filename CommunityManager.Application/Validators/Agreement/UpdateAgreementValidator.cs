using FluentValidation;
using CommunityManager.Application.DTOs.Agreement;

namespace CommunityManager.Application.Validators.Agreement
{
    public class UpdateAgreementValidator : AbstractValidator<AgreementUpdateDTO>
    {
        public UpdateAgreementValidator()
        {
            RuleFor(x => x.MeetingId).NotEmpty().WithMessage("MeetingId is required");

            RuleFor(x => x.Description).MaximumLength(1000).WithMessage("Description cannot exceed 1000 characters")
            .MinimumLength(10).WithMessage("Description must be at least 10 characters long");
        }
    }
}
