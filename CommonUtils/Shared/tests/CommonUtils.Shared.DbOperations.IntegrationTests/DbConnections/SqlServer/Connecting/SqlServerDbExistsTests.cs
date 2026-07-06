using CommonUtils.Shared.DbOperations.IntegrationTests.DbConnections.Base.Connecting;
using CommonUtils.Shared.DbOperations.IntegrationTests.TestInfrastructure.Constants;
using CommonUtils.Shared.DbOperations.IntegrationTests.TestInfrastructure.DatabaseFixtures;
using CommonUtils.Shared.DbOperations.IntegrationTests.TestInfrastructure.DatabaseFixtures.ReusableCollections;

namespace CommonUtils.Shared.DbOperations.IntegrationTests.DbConnections.SqlServer.Connecting;

[Collection(nameof(SqlServerDatabaseFixtureCollection))]
public sealed class SqlServerDbExistsTests : BaseDbExistsTests
{
    public SqlServerDbExistsTests(SqlServerDatabaseFixture fixture)
        : base(fixture, SqlServerTestConstants.CREATE_DATABASE_SQL)
    {
    }
}
