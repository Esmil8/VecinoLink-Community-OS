using FluentValidation;
using CommunityManager.Application.DTOs.Attendance;

namespace CommunityManager.Application.Validators.Attendance
{
    public class UpdateAttendanceValidator : AbstractValidator<AttendanceUpdateDTO>
    {
        public UpdateAttendanceValidator()
        {
            RuleFor(x => x.MeetingId).NotEmpty().WithMessage("MeetingId is required");

            RuleFor(x => x.MemberId).NotEmpty().WithMessage("MemberId is required");

            RuleFor(x => x.Note).MaximumLength(500).WithMessage("Note cannot exceed 500 characters");
        }
    }
}
