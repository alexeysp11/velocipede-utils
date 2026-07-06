using FluentAssertions;
using CommonUtils.Shared.DbOperations.Factories;
using CommonUtils.Shared.DbOperations.DbConnections;
using CommonUtils.Shared.DbOperations.Enums;

namespace CommonUtils.Shared.DbOperations.Tests.DbConnections.Base;

/// <summary>
/// Base class for testing database exist operation.
/// </summary>
public abstract class BaseDbConnectionDbExistsTests
{
    private readonly VelocipedeDatabaseType _databaseType;

    /// <summary>
    /// Default constructor.
    /// </summary>
    /// <param name="databaseType">Database type.</param>
    protected BaseDbConnectionDbExistsTests(VelocipedeDatabaseType databaseType)
    {
        _databaseType = databaseType;
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    public void DbExists_ConnectionStringIsNullOrEmpty_ThrowsInvalidOperationException(string connectionString)
    {
        // Arrange.
        using IVelocipedeDbConnection dbConnection = VelocipedeDbConnectionFactory.InitializeDbConnection(_databaseType, connectionString);
        Action act = () => dbConnection.DbExists();

        // Act & Assert.
        act.Should().Throw<InvalidOperationException>();
    }
}
