using CommonUtils.Shared.DbOperations.IntegrationTests.DbConnections.Base.Queries;
using CommonUtils.Shared.DbOperations.IntegrationTests.TestInfrastructure.Constants;
using CommonUtils.Shared.DbOperations.IntegrationTests.TestInfrastructure.DatabaseFixtures;

namespace CommonUtils.Shared.DbOperations.IntegrationTests.DbConnections.Sqlite.Queries;

public sealed class SqlitePaginationTests : BasePaginationTests, IClassFixture<SqliteDatabaseFixture>
{
    public SqlitePaginationTests(SqliteDatabaseFixture fixture)
        : base(fixture, SqliteTestConstants.CREATE_DATABASE_SQL)
    {
    }
}
