// This class is corrently excluded due to .NET MySQL errors "The given key was not present in the dictionary".

#define EXCLUDE_MYSQL_PROVIDER

#if !EXCLUDE_MYSQL_PROVIDER

using CommonUtils.Shared.DbOperations.Enums;
using CommonUtils.Shared.DbOperations.Tests.DbConnections.Base;

namespace CommonUtils.Shared.DbOperations.Tests.DbConnections.Mysql
{
    public sealed class MysqlDbConnectionIsConnectedTests : BaseDbConnectionIsConnectedTests
    {
        public MysqlDbConnectionIsConnectedTests() : base(DatabaseType.MySQL)
        {
            _connectionString = "Server=myServerAddress;Database=myDataBase;Uid=myUsername;Pwd=myPassword;";
        }
    }
}

#endif
