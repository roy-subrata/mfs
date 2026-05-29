using FluentValidation;
using MFS.Accounting.Domain;

namespace MFS.Accounting.Application.Commands.PostJournalEntry;

public sealed class PostJournalEntryValidator : AbstractValidator<PostJournalEntryCommand>
{
    public PostJournalEntryValidator()
    {
        RuleFor(x => x.EntryDate).NotEmpty();
        RuleFor(x => x.Description).NotEmpty().MaximumLength(500);
        RuleFor(x => x.ReferenceNo).NotEmpty().MaximumLength(50);
        RuleFor(x => x.EntryType).NotEmpty()
            .Must(t => Enum.TryParse<JournalEntryType>(t, true, out _))
            .WithMessage($"EntryType must be one of: {string.Join(", ", Enum.GetNames<JournalEntryType>())}");
        RuleFor(x => x.Lines).NotEmpty().WithMessage("At least two lines are required.")
            .Must(l => l.Count >= 2).WithMessage("A journal entry requires at least two lines.");
        RuleForEach(x => x.Lines).ChildRules(line =>
        {
            line.RuleFor(l => l.AccountId).GreaterThan(0);
            line.RuleFor(l => l.Amount).GreaterThan(0);
            line.RuleFor(l => l.Side).Must(s => s == "Debit" || s == "Credit")
                .WithMessage("Side must be 'Debit' or 'Credit'.");
        });
    }
}
