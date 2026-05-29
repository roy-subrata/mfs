using MFS.SharedKernel.Domain;

namespace MFS.Loans.Domain;

/// <summary>Defines the terms of a loan product (e.g. general, seasonal, micro-enterprise).</summary>
public class LoanProduct : AggregateRoot
{
    public string ProductCode { get; private set; } = default!;
    public string ProductName { get; private set; } = default!;
    public decimal MinAmount { get; private set; }
    public decimal MaxAmount { get; private set; }
    public decimal FlatInterestRate { get; private set; }   // e.g. 12.5 = 12.5% flat per annum
    public decimal ServiceChargeRate { get; private set; }  // upfront service charge %
    public int MinTenureWeeks { get; private set; }
    public int MaxTenureWeeks { get; private set; }
    public RepaymentFrequency Frequency { get; private set; }
    public bool IsActive { get; private set; } = true;

    private LoanProduct() { }

    public static LoanProduct Create(
        string productCode,
        string productName,
        decimal minAmount,
        decimal maxAmount,
        decimal flatInterestRate,
        decimal serviceChargeRate,
        int minTenureWeeks,
        int maxTenureWeeks,
        RepaymentFrequency frequency)
    {
        return new LoanProduct
        {
            ProductCode = productCode,
            ProductName = productName,
            MinAmount = minAmount,
            MaxAmount = maxAmount,
            FlatInterestRate = flatInterestRate,
            ServiceChargeRate = serviceChargeRate,
            MinTenureWeeks = minTenureWeeks,
            MaxTenureWeeks = maxTenureWeeks,
            Frequency = frequency,
        };
    }

    /// <summary>Calculates installment amount using flat-rate method per MRA guidelines.</summary>
    public decimal CalculateInstallment(decimal principal, int tenureInstallments)
    {
        var periodsPerYear = Frequency switch
        {
            RepaymentFrequency.Monthly  => 12m,
            RepaymentFrequency.Biweekly => 26m,
            _                           => 52m,
        };
        var tenureYears = tenureInstallments / periodsPerYear;
        var totalInterest = principal * (FlatInterestRate / 100m) * tenureYears;
        return Math.Round((principal + totalInterest) / tenureInstallments, 2);
    }

    public decimal CalculateServiceCharge(decimal principal) =>
        Math.Round(principal * (ServiceChargeRate / 100m), 2);
}

public enum RepaymentFrequency { Weekly, Biweekly, Monthly }
