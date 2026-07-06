using CommonUtils.Shared.DbOperations.IntegrationTests.DbConnections.Base.DDL;
using CommonUtils.Shared.DbOperations.IntegrationTests.TestInfrastructure.Constants;
using CommonUtils.Shared.DbOperations.IntegrationTests.TestInfrastructure.DatabaseFixtures;
using CommonUtils.Shared.DbOperations.IntegrationTests.TestInfrastructure.DatabaseFixtures.ReusableCollections;

namespace CommonUtils.Shared.DbOperations.IntegrationTests.DbConnections.SqlServer.DDL;

[Collection(nameof(SqlServerDatabaseFixtureCollection))]
public sealed class SqlServerCreateDbTests : BaseCreateDbTests
{
    public SqlServerCreateDbTests(SqlServerDatabaseFixture fixture)
        : base(fixture, SqlServerTestConstants.CREATE_DATABASE_SQL)
    {
    }

    [Fact(Skip = "This test is unstable due to the login issue in MS SQL when reconnecting multiple times")]
    public override void CreateDb_ConnectAndSetNotExistingDbUsingSetters()
    {
    }

    [Fact(Skip = "This test is unstable due to the login issue in MS SQL when reconnecting multiple times")]
    public override void CreateDb_CreateNotExistingDbUsingExtensionMethod()
    {
    }
}
