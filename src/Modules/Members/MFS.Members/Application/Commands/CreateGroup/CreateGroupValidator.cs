using FluentValidation;

namespace MFS.Members.Application.Commands.CreateGroup;

public sealed class CreateGroupValidator : AbstractValidator<CreateGroupCommand>
{
    private static readonly string[] Days =
        Enum.GetNames<DayOfWeek>();

    public CreateGroupValidator()
    {
        RuleFor(x => x.GroupCode).NotEmpty().MaximumLength(20);
        RuleFor(x => x.GroupName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.CenterId).GreaterThan(0);
        RuleFor(x => x.LeaderName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.MeetingDay).NotEmpty()
            .Must(d => Days.Contains(d, StringComparer.OrdinalIgnoreCase))
            .WithMessage($"MeetingDay must be one of: {string.Join(", ", Days)}");
        RuleFor(x => x.MeetingTime).NotEmpty()
            .Must(t => TimeOnly.TryParse(t, out _))
            .WithMessage("MeetingTime must be a valid time (e.g. 09:00).");
    }
}
