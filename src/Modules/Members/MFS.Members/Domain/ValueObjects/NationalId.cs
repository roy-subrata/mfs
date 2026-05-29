using MFS.SharedKernel.Domain;
using System.Text.RegularExpressions;

namespace MFS.Members.Domain.ValueObjects;

/// <summary>Bangladesh NID: 10 or 17 digits.</summary>
public sealed class NationalId : ValueObject
{
    public string Value { get; }

    private NationalId(string value) => Value = value;

    public static NationalId Create(string value)
    {
        value = value?.Trim() ?? string.Empty;
        if (!Regex.IsMatch(value, @"^\d{10}$|^\d{17}$"))
            throw new ArgumentException("NID must be 10 or 17 digits.");
        return new NationalId(value);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value;
}
