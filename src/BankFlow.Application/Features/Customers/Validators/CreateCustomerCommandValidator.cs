using FluentValidation;

namespace BankFlow.Application.Features.Customers.Validators;

public sealed class CreateCustomerCommandValidator : AbstractValidator<CreateCustomerCommand>
{
    public CreateCustomerCommandValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.NationalId)
            .NotEmpty()
            .MaximumLength(30);
    }
}