using System.Data.Common;
using CommonUtils.Shared.DbOperations.Enums;
using CommonUtils.Shared.DbOperations.IntegrationTests.TestInfrastructure.DbContexts;

namespace CommonUtils.Shared.DbOperations.IntegrationTests.TestInfrastructure.DatabaseFixtures;

/// <summary>
/// Interface for database fixture.
/// </summary>
public interface IDatabaseFixture : IAsyncLifetime
{
    /// <summary>
    /// Database name.
    /// </summary>
    string? DatabaseName { get; }

    /// <summary>
    /// Connection string.
    /// </summary>
    string ConnectionString { get; }

    /// <summary>
    /// The identifier of the container.
    /// </summary>
    string ContainerId { get; }

    /// <summary>
    /// Database type.
    /// </summary>
    VelocipedeDatabaseType DatabaseType { get; }

    /// <summary>
    /// Initialize and get .NET <see cref="DbConnection"/>.
    /// </summary>
    /// <returns>.NET <see cref="DbConnection"/></returns>
    DbConnection GetDbConnection();

    /// <summary>
    /// Get database context that contains test models.
    /// </summary>
    /// <returns>Instance of <see cref="TestDbContext"/>.</returns>
    TestDbContext GetTestDbContext();
}
