using CommonUtils.Shared.DbOperations.Enums;
using CommonUtils.Shared.DbOperations.Tests.DbConnections.Base;

namespace CommonUtils.Shared.DbOperations.Tests.DbConnections.Sqlite;

public sealed class SqliteDbConnectionIsConnectedTests : BaseDbConnectionIsConnectedTests
{
    /// <summary>
    /// Default constructor.
    /// </summary>
    public SqliteDbConnectionIsConnectedTests() : base(VelocipedeDatabaseType.SQLite)
    {
        _connectionString = "Data Source=SqliteDbConnectionIsConnectedTests/SqliteDbConnectionIsConnectedTests.db;Mode=ReadWriteCreate;Cache=Shared;Foreign Keys=True;";
    }
}
