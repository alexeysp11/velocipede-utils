using CommonUtils.Shared.DbOperations.IntegrationTests.DbConnections.Base.Metadata;
using CommonUtils.Shared.DbOperations.IntegrationTests.TestInfrastructure.Constants;
using CommonUtils.Shared.DbOperations.IntegrationTests.TestInfrastructure.DatabaseFixtures;

namespace CommonUtils.Shared.DbOperations.IntegrationTests.DbConnections.Sqlite.Metadata;

public sealed class SqliteGetForeignKeysTests : BaseGetForeignKeysTests, IClassFixture<SqliteDatabaseFixture>
{
    public SqliteGetForeignKeysTests(SqliteDatabaseFixture fixture)
        : base(fixture, SqliteTestConstants.CREATE_DATABASE_SQL)
    {
    }
}
