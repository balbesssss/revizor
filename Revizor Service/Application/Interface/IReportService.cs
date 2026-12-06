using Revizor_Service.Application.Response;

namespace Revizor_Service.Application.Interface;

public interface IReportService
{
    string CreateDocumentReportRevizor(string userNameInitials, List<RecordItem> records, DateTime reportDate);
    string CreateDocumentReportAdmin(Dictionary<string, List<RecordItem>> recordsByUser, DateTime reportDate);
}
