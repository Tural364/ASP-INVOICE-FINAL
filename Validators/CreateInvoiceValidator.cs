using FluentValidation;
using InvoiceManager.DTO.InvoiceDTO;

namespace InvoiceManager.Validations;

public class CreateInvoiceValidator : AbstractValidator<CreatedInvoiceDto>
{
    public CreateInvoiceValidator()
    {
        RuleFor(x => x.CustomerId)
            .NotEmpty().WithMessage("CustomerId is required")
            .GreaterThan(0).WithMessage("CustomerId must be greater than 0");

        RuleFor(x => x.StartDate)
            .NotEmpty().WithMessage("StartDate is required");

        RuleFor(x => x.EndDate)
            .NotEmpty().WithMessage("EndDate is required")
            .GreaterThan(x => x.StartDate)
            .WithMessage("EndDate must be greater than StartDate");

        RuleFor(x => x.Rows)
            .NotEmpty().WithMessage("Invoice must contain at least one row");
    }
}