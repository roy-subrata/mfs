using FluentValidation;

namespace MFS.Collections.Application.Commands.PostCollectionSheet;

public sealed class PostCollectionSheetValidator : AbstractValidator<PostCollectionSheetCommand>
{
    public PostCollectionSheetValidator() => RuleFor(x => x.SheetId).GreaterThan(0);
}
