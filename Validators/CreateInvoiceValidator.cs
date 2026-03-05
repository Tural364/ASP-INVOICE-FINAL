using FluentValidation;
using InvoiceManager.DTO.InvoiceDTO;

namespace InvoiceManager.Validations;

public class CreateInvoiceValidator : AbstractValidator<CreatedInvoiceDto>
{
    public CreateInvoiceValidator()
    {
        RuleFor(x => x.CustomerId)
            .GreaterThan(0)
            .WithMessage("CustomerId must be greater than 0");
        RuleFor(x => x.StartDate)
            .NotEmpty()
            .WithMessage("StartDate is required");
        RuleFor(x => x.EndDate)
            .GreaterThan(x => x.StartDate)
            .WithMessage("EndDate must be greater than StartDate");
        RuleFor(x => x.Rows)
            .NotEmpty()
            .WithMessage("Invoice must contain at least one row");
        RuleForEach(x => x.Rows).ChildRules(row =>
        {
            row.RuleFor(x => x.Service)
                .NotEmpty()
                .WithMessage("Service is required");

            row.RuleFor(x => x.Quantity)
                .GreaterThan(0)
                .WithMessage("Quantity must be greater than 0");

            row.RuleFor(x => x.Rate)
                .GreaterThan(0)
                .WithMessage("Rate must be greater than 0");
        });
    }
}