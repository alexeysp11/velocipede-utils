using CommonUtils.Shared.DbOperations.IntegrationTests.DbConnections.Base.Queries;
using CommonUtils.Shared.DbOperations.IntegrationTests.TestInfrastructure.Constants;
using CommonUtils.Shared.DbOperations.IntegrationTests.TestInfrastructure.DatabaseFixtures;

namespace CommonUtils.Shared.DbOperations.IntegrationTests.DbConnections.Sqlite.Queries;

public sealed class SqliteQueryDataTableTests : BaseQueryDataTableTests, IClassFixture<SqliteDatabaseFixture>
{
    public SqliteQueryDataTableTests(SqliteDatabaseFixture fixture)
        : base(fixture, SqliteTestConstants.CREATE_DATABASE_SQL)
    {
    }
}
