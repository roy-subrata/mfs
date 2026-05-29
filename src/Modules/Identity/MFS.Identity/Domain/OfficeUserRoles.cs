namespace MFS.Identity.Domain;

public static class OfficeUserRoles
{
    public const string Admin          = "admin";
    public const string BranchManager  = "branch_manager";
    public const string FieldOfficer   = "field_officer";
    public const string LoanOfficer    = "loan_officer";
    public const string Accountant     = "accountant";
    public const string Viewer         = "viewer";

    public static readonly IReadOnlySet<string> All = new HashSet<string>
    {
        Admin, BranchManager, FieldOfficer, LoanOfficer, Accountant, Viewer
    };
}
