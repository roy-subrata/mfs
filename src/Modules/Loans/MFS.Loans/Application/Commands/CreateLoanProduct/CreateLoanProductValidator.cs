using FluentValidation;

namespace MFS.Loans.Application.Commands.CreateLoanProduct;

public sealed class CreateLoanProductValidator : AbstractValidator<CreateLoanProductCommand>
{
    public CreateLoanProductValidator()
    {
        RuleFor(x => x.ProductCode).NotEmpty().MaximumLength(20);
        RuleFor(x => x.ProductName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.MinAmount).GreaterThan(0);
        RuleFor(x => x.MaxAmount).GreaterThan(x => x.MinAmount)
            .WithMessage("Max amount must be greater than min amount.");
        RuleFor(x => x.FlatInterestRate).InclusiveBetween(0m, 50m)
            .WithMessage("Flat interest rate must be between 0% and 50%.");
        RuleFor(x => x.ServiceChargeRate).InclusiveBetween(0m, 10m);
        RuleFor(x => x.MinTenureWeeks).GreaterThan(0);
        RuleFor(x => x.MaxTenureWeeks).GreaterThan(x => x.MinTenureWeeks);
        RuleFor(x => x.Frequency).Must(f => new[] { "Weekly", "Biweekly", "Monthly" }.Contains(f))
            .WithMessage("Frequency must be Weekly, Biweekly, or Monthly.");
    }
}
