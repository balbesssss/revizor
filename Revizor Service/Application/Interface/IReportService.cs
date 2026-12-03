using Revizor_Service.Domain.Entity;

namespace Revizor_Service.Application.Interface;

public interface IReportService
{
    Task<int> CreateDocumentReportRevizor(User user, Guid planId, CancellationToken ct);
    Task<int> CreateDocumentReportAdmin(User user, Guid planId, CancellationToken ct);
}
