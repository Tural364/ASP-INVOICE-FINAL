using FluentValidation;
using InvoiceManager.DTO.UserDTO;

namespace InvoiceManager.Validations;

public class UpdateProfileValidator : AbstractValidator<UpdateProfileRequest>
{
    public UpdateProfileValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required")
            .MinimumLength(3).WithMessage("Name too short");
    }
}