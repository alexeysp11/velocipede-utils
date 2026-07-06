using CommonUtils.Shared.DbOperations.IntegrationTests.DbConnections.Base.DDL;
using CommonUtils.Shared.DbOperations.IntegrationTests.TestInfrastructure.Constants;
using CommonUtils.Shared.DbOperations.IntegrationTests.TestInfrastructure.DatabaseFixtures;

namespace CommonUtils.Shared.DbOperations.IntegrationTests.DbConnections.Sqlite.DDL;

public sealed class SqliteCreateDbIfNotExistsTests : BaseCreateDbIfNotExistsTests, IClassFixture<SqliteDatabaseFixture>
{
    public SqliteCreateDbIfNotExistsTests(SqliteDatabaseFixture fixture)
        : base(fixture, SqliteTestConstants.CREATE_DATABASE_SQL)
    {
    }
}
