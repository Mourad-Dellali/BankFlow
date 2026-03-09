using FluentValidation;

namespace BankFlow.Application.Features.Accounts.Validators;

public sealed class CreateBankAccountCommandValidator : AbstractValidator<CreateBankAccountCommand>
{
    public CreateBankAccountCommandValidator()
    {
        RuleFor(x => x.CustomerId)
            .NotEmpty();

        RuleFor(x => x.Currency)
            .NotEmpty()
            .Length(3)
            .Matches("^[A-Za-z]{3}$");

        RuleFor(x => x.InitialDeposit)
            .GreaterThanOrEqualTo(0m);
    }
}