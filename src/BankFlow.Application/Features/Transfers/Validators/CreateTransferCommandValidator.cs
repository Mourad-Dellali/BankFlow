using FluentValidation;

namespace BankFlow.Application.Features.Transfers.Validators;

public sealed class CreateTransferCommandValidator : AbstractValidator<CreateTransferCommand>
{
    public CreateTransferCommandValidator()
    {
        RuleFor(x => x.SourceAccountId)
            .NotEmpty();

        RuleFor(x => x.DestinationAccountId)
            .NotEmpty();

        RuleFor(x => x)
            .Must(x => x.SourceAccountId != x.DestinationAccountId)
            .WithMessage("Source and destination accounts must be different.");

        RuleFor(x => x.Amount)
            .GreaterThan(0m);

        RuleFor(x => x.Currency)
            .NotEmpty()
            .Length(3)
            .Matches("^[A-Za-z]{3}$");

        RuleFor(x => x.Reference)
            .NotEmpty()
            .MaximumLength(300);

        RuleFor(x => x.InitiatedBy)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.IdempotencyKey)
            .MaximumLength(200)
            .When(x => !string.IsNullOrWhiteSpace(x.IdempotencyKey));
    }
}