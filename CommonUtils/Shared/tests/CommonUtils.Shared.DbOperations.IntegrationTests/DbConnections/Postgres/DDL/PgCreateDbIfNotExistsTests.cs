using CommonUtils.Shared.DbOperations.IntegrationTests.DbConnections.Base.DDL;
using CommonUtils.Shared.DbOperations.IntegrationTests.TestInfrastructure.Constants;
using CommonUtils.Shared.DbOperations.IntegrationTests.TestInfrastructure.DatabaseFixtures;
using CommonUtils.Shared.DbOperations.IntegrationTests.TestInfrastructure.DatabaseFixtures.ReusableCollections;

namespace CommonUtils.Shared.DbOperations.IntegrationTests.DbConnections.Postgres.DDL;

[Collection(nameof(PgDatabaseFixtureCollection))]
public sealed class PgCreateDbIfNotExistsTests : BaseCreateDbIfNotExistsTests
{
    public PgCreateDbIfNotExistsTests(PgDatabaseFixture fixture)
        : base(fixture, PgTestConstants.CREATE_DATABASE_SQL)
    {
    }
}
