using CommonUtils.Shared.DbOperations.IntegrationTests.DbConnections.Base.Connecting;
using CommonUtils.Shared.DbOperations.IntegrationTests.TestInfrastructure.Constants;
using CommonUtils.Shared.DbOperations.IntegrationTests.TestInfrastructure.DatabaseFixtures;

namespace CommonUtils.Shared.DbOperations.IntegrationTests.DbConnections.Sqlite.Connecting;

public sealed class SqliteOpenDbTests : BaseOpenDbTests, IClassFixture<SqliteDatabaseFixture>
{
    public SqliteOpenDbTests(SqliteDatabaseFixture fixture)
        : base(fixture, SqliteTestConstants.CREATE_DATABASE_SQL)
    {
    }
}
