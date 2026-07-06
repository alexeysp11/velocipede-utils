using CommonUtils.Shared.DbOperations.IntegrationTests.DbConnections.Base.Metadata;
using CommonUtils.Shared.DbOperations.IntegrationTests.TestInfrastructure.Constants;
using CommonUtils.Shared.DbOperations.IntegrationTests.TestInfrastructure.DatabaseFixtures;
using CommonUtils.Shared.DbOperations.IntegrationTests.TestInfrastructure.DatabaseFixtures.ReusableCollections;

namespace CommonUtils.Shared.DbOperations.IntegrationTests.DbConnections.SqlServer.Metadata;

[Collection(nameof(SqlServerDatabaseFixtureCollection))]
public sealed class SqlServerGetForeignKeysTests : BaseGetForeignKeysTests
{
    public SqlServerGetForeignKeysTests(SqlServerDatabaseFixture fixture)
        : base(fixture, SqlServerTestConstants.CREATE_DATABASE_SQL)
    {
    }
}
