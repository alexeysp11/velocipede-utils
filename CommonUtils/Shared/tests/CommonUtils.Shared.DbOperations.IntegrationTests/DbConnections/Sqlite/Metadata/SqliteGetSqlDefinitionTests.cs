using CommonUtils.Shared.DbOperations.IntegrationTests.DbConnections.Base.Metadata;
using CommonUtils.Shared.DbOperations.IntegrationTests.TestInfrastructure.Constants;
using CommonUtils.Shared.DbOperations.IntegrationTests.TestInfrastructure.DatabaseFixtures;

namespace CommonUtils.Shared.DbOperations.IntegrationTests.DbConnections.Sqlite.Metadata;

public sealed class SqliteGetSqlDefinitionTests : BaseGetSqlDefinitionTests, IClassFixture<SqliteDatabaseFixture>
{
    public SqliteGetSqlDefinitionTests(SqliteDatabaseFixture fixture)
        : base(fixture, SqliteTestConstants.CREATE_DATABASE_SQL, SqliteTestConstants.CREATE_TESTMODELS_SQL, SqliteTestConstants.CREATE_TESTUSERS_SQL)
    {
    }
}
