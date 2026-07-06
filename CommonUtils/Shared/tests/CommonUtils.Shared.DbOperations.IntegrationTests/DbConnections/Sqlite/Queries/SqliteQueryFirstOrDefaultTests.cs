using CommonUtils.Shared.DbOperations.IntegrationTests.DbConnections.Base.Queries;
using CommonUtils.Shared.DbOperations.IntegrationTests.TestInfrastructure.Constants;
using CommonUtils.Shared.DbOperations.IntegrationTests.TestInfrastructure.DatabaseFixtures;

namespace CommonUtils.Shared.DbOperations.IntegrationTests.DbConnections.Sqlite.Queries;

public sealed class SqliteQueryFirstOrDefaultTests : BaseQueryFirstOrDefaultTests, IClassFixture<SqliteDatabaseFixture>
{
    public SqliteQueryFirstOrDefaultTests(SqliteDatabaseFixture fixture)
        : base(fixture, SqliteTestConstants.CREATE_DATABASE_SQL)
    {
    }
}
