using Dapper;
using FluentAssertions;
using System.Data.Common;
using CommonUtils.Shared.DbOperations.DbConnections;
using CommonUtils.Shared.DbOperations.IntegrationTests.DbConnections.Base.Queries;
using CommonUtils.Shared.DbOperations.IntegrationTests.TestInfrastructure.Constants;
using CommonUtils.Shared.DbOperations.IntegrationTests.TestInfrastructure.DatabaseFixtures;
using CommonUtils.Shared.DbOperations.IntegrationTests.TestInfrastructure.DatabaseFixtures.ReusableCollections;

namespace CommonUtils.Shared.DbOperations.IntegrationTests.DbConnections.SqlServer.Queries;

[Collection(nameof(SqlServerDatabaseFixtureCollection))]
public sealed class SqlServerTransactionsTests : BaseTransactionsTests
{
    public SqlServerTransactionsTests(SqlServerDatabaseFixture fixture)
        : base(fixture, SqlServerTestConstants.CREATE_DATABASE_SQL)
    {
    }

    [Fact]
    public override async Task QueryFirstOrDefaultAsync_SameConnection_ConnectionAndTransaction()
    {
        // Arrange.
        using IVelocipedeDbConnection velocipedeConnection = _fixture.GetVelocipedeDbConnection().OpenDb().BeginTransaction();
        DbConnection connection = velocipedeConnection.Connection!;

        // Act.
        velocipedeConnection.IsConnected.Should().BeTrue();
        _ = await velocipedeConnection.QueryFirstOrDefaultAsync<int>("SELECT 1");
        Func<Task<int>> act = async () => await connection.QueryFirstOrDefaultAsync<int>("SELECT 2");

        // Assert.
        await act
            .Should()
            .ThrowAsync<InvalidOperationException>();
    }
}
