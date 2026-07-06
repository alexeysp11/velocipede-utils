using CommonUtils.Shared.DbOperations.Tests.DbConnections.Base;

namespace CommonUtils.Shared.DbOperations.Tests.DbConnections.SqlServer;

public sealed class SqlServerDbConnectionCreateDbTests : BaseDbConnectionCreateDbTests
{
    /// <summary>
    /// Default constructor.
    /// </summary>
    public SqlServerDbConnectionCreateDbTests() : base(Enums.VelocipedeDatabaseType.MSSQL)
    {
    }
}
