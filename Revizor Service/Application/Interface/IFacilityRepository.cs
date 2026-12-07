using Revizor_Service.Domain.Entity;

namespace Revizor_Service.Application.Interface;

public interface IFacilityRepository
{
    Task<(List<Facility>, int)> GetPagedFacility
    (
        CancellationToken ct,
        int page,
        int pageSize,
        string? search,
        string? sortBy,
        bool desc
    );
    void DeleteAsync(Facility facility);
    Task<Facility?> GetByIdAsync(Guid id, CancellationToken ct);
    Task AddAsync(Facility dto, CancellationToken ct);
    Task SaveChangesAsync(CancellationToken ct);
    Task<List<Facility>> GetAllAsync(CancellationToken ct);
}
