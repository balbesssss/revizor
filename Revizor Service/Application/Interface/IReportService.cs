using Revizor_Service.Application.Command.Report;

namespace Revizor_Service.Application.Interface;

public interface IReportService
{
    Task<int> CreateDocumentReportRevizor(Guid planId, UserReport user, CancellationToken ct);
    Task<int> CreateDocumentReportAdmin(Guid planId, UserReport user, CancellationToken ct);
}
