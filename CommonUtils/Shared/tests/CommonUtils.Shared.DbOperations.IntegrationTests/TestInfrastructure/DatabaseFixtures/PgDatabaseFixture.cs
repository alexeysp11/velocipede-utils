using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Testcontainers.PostgreSql;
using CommonUtils.Shared.DbOperations.DbConnections;
using CommonUtils.Shared.DbOperations.Enums;
using CommonUtils.Shared.DbOperations.IntegrationTests.TestInfrastructure.DbContexts;

namespace CommonUtils.Shared.DbOperations.IntegrationTests.TestInfrastructure.DatabaseFixtures;

/// <summary>
/// PostgreSQL fixture.
/// </summary>
public sealed class PgDatabaseFixture : IDatabaseFixture
{
    private readonly PostgreSqlContainer container;

    /// <inheritdoc/>
    public string? DatabaseName => PgDbConnection.GetDatabaseName(ConnectionString);

    /// <inheritdoc/>
    public string ConnectionString => container.GetConnectionString();

    /// <inheritdoc/>
    public string ContainerId => $"{container.Id}";

    /// <inheritdoc/>
    public VelocipedeDatabaseType DatabaseType => VelocipedeDatabaseType.PostgreSQL;

    /// <summary>
    /// Default constructor.
    /// </summary>
    public PgDatabaseFixture()
    {
        container = new PostgreSqlBuilder()
            .WithEnvironment("POSTGRES_HOST_AUTH_METHOD", "password")
            .Build();
    }

    /// <inheritdoc/>
    public DbConnection GetDbConnection()
        => new NpgsqlConnection(ConnectionString);

    /// <inheritdoc/>
    public TestDbContext GetTestDbContext()
    {
        var optionsBuilder = new DbContextOptionsBuilder<TestDbContext>();
        optionsBuilder.UseNpgsql(ConnectionString);

        return new TestDbContext(optionsBuilder.Options);
    }

    /// <inheritdoc/>
    public Task InitializeAsync()
        => container.StartAsync();

    /// <inheritdoc/>
    public Task DisposeAsync()
        => container.DisposeAsync().AsTask();
}
