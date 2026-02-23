using FluentValidation;
using InvoiceManager.DTO.InvoiceRowDTO;

namespace InvoiceManager.Validations;

public class CreateInvoiceRowValidator : AbstractValidator<InvoiceRowDto>
{
    public CreateInvoiceRowValidator()
    {
        RuleFor(x => x.Service)
            .NotEmpty().WithMessage("Service is required");

        RuleFor(x => x.Quantity)
            .GreaterThan(0).WithMessage("Quantity must be greater than 0");

        RuleFor(x => x.Rate)
            .GreaterThan(0).WithMessage("Rate must be greater than 0");
    }
}