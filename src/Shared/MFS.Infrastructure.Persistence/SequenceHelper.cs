using Microsoft.EntityFrameworkCore;

namespace MFS.Infrastructure.Persistence;

/// <summary>
/// Fetches the next value from a SQL Server sequence atomically.
/// Eliminates the CountAsync+1 race condition for sequential code generation.
/// </summary>
public static class SequenceHelper
{
    public static async Task<long> NextValueAsync(DbContext db, string schema, string sequenceName, CancellationToken ct = default)
    {
        // schema and sequenceName are developer-supplied identifiers from module code, not user input.
        // Validate character set to prevent injection before composing the SQL identifier.
        if (!IsValidIdentifier(schema) || !IsValidIdentifier(sequenceName))
            throw new ArgumentException($"Invalid sequence identifier: '{schema}.{sequenceName}'");

        // NEXT VALUE FOR requires dynamic SQL — the sequence identifier cannot be parameterized in T-SQL.
        // Injection is prevented by IsValidIdentifier above.
#pragma warning disable EF1002
        return await db.Database
            .SqlQueryRaw<long>($"SELECT NEXT VALUE FOR [{schema}].[{sequenceName}]")
            .FirstAsync(ct);
#pragma warning restore EF1002
    }

    private static bool IsValidIdentifier(string s) =>
        !string.IsNullOrEmpty(s) && s.All(c => char.IsLetterOrDigit(c) || c == '_');
}
