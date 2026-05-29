using FluentValidation;

namespace MFS.Collections.Application.Commands.SubmitCollectionSheet;

public sealed class SubmitCollectionSheetValidator : AbstractValidator<SubmitCollectionSheetCommand>
{
    public SubmitCollectionSheetValidator() => RuleFor(x => x.SheetId).GreaterThan(0);
}
