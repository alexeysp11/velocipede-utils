using CommonUtils.Shared.DbOperations.Tests.DbConnections.Base;

namespace CommonUtils.Shared.DbOperations.Tests.DbConnections.Postgres;

public sealed class PgDbConnectionCreateDbTests : BaseDbConnectionCreateDbTests
{
    /// <summary>
    /// Default constructor.
    /// </summary>
    public PgDbConnectionCreateDbTests() : base(Enums.VelocipedeDatabaseType.PostgreSQL)
    {
    }
}
