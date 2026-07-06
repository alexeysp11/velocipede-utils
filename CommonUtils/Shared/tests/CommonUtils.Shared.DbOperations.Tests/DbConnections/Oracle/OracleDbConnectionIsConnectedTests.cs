// The Oracle provider is not implemented yet.

#define EXCLUDE_ORACLE_PROVIDER

#if !EXCLUDE_ORACLE_PROVIDER

using CommonUtils.Shared.DbOperations.Enums;
using CommonUtils.Shared.DbOperations.Tests.DbConnections.Base;

namespace CommonUtils.Shared.DbOperations.Tests.DbConnections.Oracle
{
    public sealed class OracleDbConnectionIsConnectedTests : BaseDbConnectionIsConnectedTests
    {
        public OracleDbConnectionIsConnectedTests() : base(DatabaseType.Oracle)
        {
            _connectionString = "Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=MyHost)(PORT=1521))(CONNECT_DATA=(SERVICE_NAME=MyService)));User ID=myusername;Password=mypassword;";
        }
    }
}

#endif
