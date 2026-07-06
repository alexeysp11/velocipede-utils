using FluentAssertions;
using CommonUtils.Shared.DbOperations.Constants;
using CommonUtils.Shared.DbOperations.DbConnections;
using CommonUtils.Shared.DbOperations.Enums;
using CommonUtils.Shared.DbOperations.Exceptions;
using CommonUtils.Shared.DbOperations.IntegrationTests.TestInfrastructure.DatabaseFixtures;

namespace CommonUtils.Shared.DbOperations.IntegrationTests.DbConnections.Base.DDL;

/// <summary>
/// Base class for testing <see cref="IVelocipedeDbConnection.CreateDb"/>.
/// </summary>
public abstract class BaseCreateDbTests : BaseDbConnectionTests
{
    protected BaseCreateDbTests(IDatabaseFixture fixture, string createDatabaseSql)
        : base(fixture, createDatabaseSql)
    {
    }

    [Fact]
    public virtual void CreateDb_ConnectAndSetNotExistingDbUsingSetters()
    {
        // Arrange.
        string dbName = Guid.NewGuid().ToString();
        using IVelocipedeDbConnection dbConnection = _fixture.GetVelocipedeDbConnection();
        if (_fixture.DatabaseType == VelocipedeDatabaseType.SQLite)
            dbName = $"{dbName}.db";

        // Act.
        dbConnection
            .OpenDb()
            .GetConnectionString(dbName, out string newConnectionString)
            .SetConnectionString(newConnectionString)
            .CreateDb()
            .SwitchDb(dbName)
            .CloseDb();
        bool dbExists = dbConnection.DbExists();

        // Assert.
        dbExists.Should().BeTrue();
    }

    [Fact]
    public virtual void CreateDb_CreateNotExistingDbUsingExtensionMethod()
    {
        // Arrange.
        string dbName = Guid.NewGuid().ToString();
        using IVelocipedeDbConnection dbConnection = _fixture.GetVelocipedeDbConnection();

        // Act.
        dbConnection
            .OpenDb()
            .CreateDb(dbName)
            .SwitchDb(dbName)
            .CloseDb();
        bool dbExists = dbConnection.DbExists();

        // Assert.
        dbExists.Should().BeTrue();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void CreateDb_NullOrEmptyConnectionString_ThrowsInvalidOperationException(string connectionString)
    {
        // Arrange.
        using IVelocipedeDbConnection dbConnection = _fixture.GetVelocipedeDbConnection();
        dbConnection.SetConnectionString(connectionString);
        Action act = () => dbConnection.CreateDb();

        // Act & Assert.
        act
            .Should()
            .Throw<InvalidOperationException>()
            .WithMessage(ErrorMessageConstants.ConnectionStringShouldNotBeNullOrEmpty);
    }

    [Theory]
    [InlineData("INCORRECT CONNECTION STRING")]
    [InlineData("connect:localhost:0000;")]
    [InlineData("connect:localhost:0000;super-connection-string")]
    public void CreateDb_IncorrectConnectionString_ThrowsVelocipedeDbConnectParamsException(string connectionString)
    {
        // Arrange.
        using IVelocipedeDbConnection dbConnection = _fixture.GetVelocipedeDbConnection();
        dbConnection.SetConnectionString(connectionString);
        Action act = () => dbConnection.CreateDb();

        // Act & Assert.
        act
            .Should()
            .Throw<VelocipedeDbConnectParamsException>()
            .WithInnerException(typeof(ArgumentException));
    }

    [Fact]
    public void CreateDb_GuidInsteadOfConnectionString_ThrowsVelocipedeDbConnectParamsException()
    {
        // Arrange.
        string connectionString = Guid.NewGuid().ToString();
        using IVelocipedeDbConnection dbConnection = _fixture.GetVelocipedeDbConnection();
        dbConnection.SetConnectionString(connectionString);
        Action act = () => dbConnection.CreateDb();

        // Act & Assert.
        act
            .Should()
            .Throw<VelocipedeDbConnectParamsException>()
            .WithInnerException(typeof(ArgumentException));
    }

    [Fact]
    public void CreateDb_ConnectionStringFromFixture_ThrowsInvalidOperationException()
    {
        // Arrange.
        using IVelocipedeDbConnection dbConnection = _fixture.GetVelocipedeDbConnection();
        Action act = () => dbConnection.CreateDb();

        // Act & Assert.
        act
            .Should()
            .Throw<InvalidOperationException>()
            .WithMessage(ErrorMessageConstants.DatabaseAlreadyExists);
    }
}
