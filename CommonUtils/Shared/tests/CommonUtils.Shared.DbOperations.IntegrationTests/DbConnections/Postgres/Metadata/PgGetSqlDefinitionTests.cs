using CommonUtils.Shared.DbOperations.IntegrationTests.DbConnections.Base.Metadata;
using CommonUtils.Shared.DbOperations.IntegrationTests.TestInfrastructure.Constants;
using CommonUtils.Shared.DbOperations.IntegrationTests.TestInfrastructure.DatabaseFixtures;
using CommonUtils.Shared.DbOperations.IntegrationTests.TestInfrastructure.DatabaseFixtures.ReusableCollections;

namespace CommonUtils.Shared.DbOperations.IntegrationTests.DbConnections.Postgres.Metadata;

[Collection(nameof(PgDatabaseFixtureCollection))]
public sealed class PgGetSqlDefinitionTests : BaseGetSqlDefinitionTests
{
    public PgGetSqlDefinitionTests(PgDatabaseFixture fixture)
        : base(fixture, PgTestConstants.CREATE_DATABASE_SQL, PgTestConstants.CREATE_TESTMODELS_SQL, PgTestConstants.CREATE_TESTUSERS_SQL)
    {
    }
}
