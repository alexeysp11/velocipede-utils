// The Oracle provider is not implemented yet.

#define EXCLUDE_ORACLE_PROVIDER

#if !EXCLUDE_ORACLE_PROVIDER

using CommonUtils.Shared.DbOperations.Tests.DbConnections.Base;

namespace CommonUtils.Shared.DbOperations.Tests.DbConnections.Oracle
{
    public sealed class OracleDbConnectionCreateDbTests : BaseDbConnectionCreateDbTests
    {
        public OracleDbConnectionCreateDbTests() : base(Enums.DatabaseType.Oracle)
        {
        }
    }
}

#endif
