using FluentValidation;
using CommunityManager.Application.DTOs.Attendance;

namespace CommunityManager.Application.Validators.Attendance
{
    public class CreateAttendanceValidator : AbstractValidator<AttendanceCreateDTO>
    {
        public CreateAttendanceValidator()
        {
            RuleFor(x => x.MeetingId).NotEmpty().WithMessage("MeetingId is required")
            .GreaterThan(0).WithMessage("MeetingId must be greater than 0");

            RuleFor(x => x.MemberId).NotEmpty().WithMessage("MemberId is required")
            .GreaterThan(0).WithMessage("MemberId must be greater than 0");

            RuleFor(x => x.Note).MaximumLength(500).WithMessage("Note cannot exceed 500 characters");
        }
    }
}
