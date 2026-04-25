using FluentValidation;
using CommunityManager.Application.DTOs.Role;

namespace CommunityManager.Application.Validators.Role
{
    public class CreateRoleValidator : AbstractValidator<RoleCreateDTO>
    {
        public CreateRoleValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Name is required")
            .MaximumLength(100).WithMessage("Name cannot exceed 100 characters")
            .MinimumLength(3).WithMessage("Name must be at least 3 characters long");
        }
    }
}
