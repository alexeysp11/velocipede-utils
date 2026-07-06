using System.Collections.Generic;
using CommonUtils.Examples.FirmsAccounting.Models.Data;

namespace CommonUtils.Examples.FirmsAccounting.Models.DbConnections;

public interface IDocsDbConnection
{
    List<DocsCalendarSum> GetDocs(int firmId);
    List<DocsCalendarSum> GetDocs();
}