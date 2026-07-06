using CommonUtils.Shared.DbOperations.IntegrationTests.DbConnections.Base.Metadata;
using CommonUtils.Shared.DbOperations.IntegrationTests.TestInfrastructure.Constants;
using CommonUtils.Shared.DbOperations.IntegrationTests.TestInfrastructure.DatabaseFixtures;
using CommonUtils.Shared.DbOperations.IntegrationTests.TestInfrastructure.DatabaseFixtures.ReusableCollections;

namespace CommonUtils.Shared.DbOperations.IntegrationTests.DbConnections.SqlServer.Metadata;

[Collection(nameof(SqlServerDatabaseFixtureCollection))]
public sealed class SqlServerGetAllDataTests : BaseGetAllDataTests
{
    /// <summary>
    /// Default constructor for creating <see cref="SqlServerGetAllDataTests"/>.
    /// </summary>
    /// <param name="fixture">Database fixture.</param>
    public SqlServerGetAllDataTests(SqlServerDatabaseFixture fixture)
        : base(fixture, SqlServerTestConstants.CREATE_DATABASE_SQL)
    {
    }
}
