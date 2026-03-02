using FluentValidation;
using InvoiceManager.DTO.UserDTO;

namespace InvoiceManager.Validations;

public class ChangePasswordValidator : AbstractValidator<ChangePasswordRequest>
{
    public ChangePasswordValidator()
    {
        RuleFor(x => x.OldPassword)
            .NotEmpty().WithMessage("Old password required");

        RuleFor(x => x.NewPassword)
            .NotEmpty().WithMessage("New password required")
            .MinimumLength(6).WithMessage("Password too short");
    }
}