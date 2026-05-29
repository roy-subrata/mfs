using MFS.SharedKernel.Domain;

namespace MFS.Members.Domain;

/// <summary>Center — a collection point where groups meet. Managed by a field officer.</summary>
public class Center : AggregateRoot
{
    public string CenterCode { get; private set; } = default!;
    public string CenterName { get; private set; } = default!;
    public string BranchCode { get; private set; } = default!;
    public string FieldOfficerId { get; private set; } = default!;
    public string Address { get; private set; } = default!;
    public string Union { get; private set; } = default!;
    public string Upazila { get; private set; } = default!;
    public string District { get; private set; } = default!;

    private Center() { }

    public static Center Create(
        string centerCode,
        string centerName,
        string branchCode,
        string fieldOfficerId,
        string address,
        string union,
        string upazila,
        string district)
    {
        var center = new Center
        {
            CenterCode = centerCode,
            CenterName = centerName,
            BranchCode = branchCode,
            FieldOfficerId = fieldOfficerId,
            Address = address,
            Union = union,
            Upazila = upazila,
            District = district,
        };
        center.IncrementVersion();
        return center;
    }
}
