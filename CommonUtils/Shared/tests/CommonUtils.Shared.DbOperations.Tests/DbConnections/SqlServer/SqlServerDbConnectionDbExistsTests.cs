using CommonUtils.Shared.DbOperations.Tests.DbConnections.Base;

namespace CommonUtils.Shared.DbOperations.Tests.DbConnections.SqlServer;

public sealed class SqlServerDbConnectionDbExistsTests : BaseDbConnectionDbExistsTests
{
    /// <summary>
    /// Default constructor.
    /// </summary>
    public SqlServerDbConnectionDbExistsTests() : base(Enums.VelocipedeDatabaseType.MSSQL)
    {
    }
}
