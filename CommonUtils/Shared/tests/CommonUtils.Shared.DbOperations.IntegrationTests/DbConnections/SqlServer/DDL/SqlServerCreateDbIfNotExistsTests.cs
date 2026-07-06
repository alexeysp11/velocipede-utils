using CommonUtils.Shared.DbOperations.IntegrationTests.DbConnections.Base.DDL;
using CommonUtils.Shared.DbOperations.IntegrationTests.TestInfrastructure.Constants;
using CommonUtils.Shared.DbOperations.IntegrationTests.TestInfrastructure.DatabaseFixtures;
using CommonUtils.Shared.DbOperations.IntegrationTests.TestInfrastructure.DatabaseFixtures.ReusableCollections;

namespace CommonUtils.Shared.DbOperations.IntegrationTests.DbConnections.SqlServer.DDL;

[Collection(nameof(SqlServerDatabaseFixtureCollection))]
public sealed class SqlServerCreateDbIfNotExistsTests : BaseCreateDbIfNotExistsTests
{
    public SqlServerCreateDbIfNotExistsTests(SqlServerDatabaseFixture fixture)
        : base(fixture, SqlServerTestConstants.CREATE_DATABASE_SQL)
    {
    }
}
