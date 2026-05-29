using MFS.SharedKernel.Domain;
using System.Text.RegularExpressions;

namespace MFS.Members.Domain.ValueObjects;

/// <summary>Bangladesh mobile number: 11 digits starting with 01.</summary>
public sealed class PhoneNumber : ValueObject
{
    public string Value { get; }

    private PhoneNumber(string value) => Value = value;

    public static PhoneNumber Create(string value)
    {
        value = value?.Trim().Replace(" ", "").Replace("-", "") ?? string.Empty;
        if (!Regex.IsMatch(value, @"^01[3-9]\d{8}$"))
            throw new ArgumentException("Phone must be a valid Bangladeshi mobile number (e.g. 01XXXXXXXXX).");
        return new PhoneNumber(value);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value;
}
