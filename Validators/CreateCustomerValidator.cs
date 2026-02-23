using FluentValidation;
using InvoiceManager.DTO.CustomerDTO;

namespace InvoiceManager.Validations;

public class CreateCustomerValidator : AbstractValidator<CreateCustomerDTO>
{
    public CreateCustomerValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Customer Name is required")
            .MinimumLength(3).WithMessage("Customer Name must be at least 3 characters long");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Invalid email format");

        RuleFor(x => x.PhoneNumber)
            .MaximumLength(30).WithMessage("PhoneNumber is too long");
    }
}