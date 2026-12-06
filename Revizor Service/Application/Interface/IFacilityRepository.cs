using Revizor_Service.Domain.Entity;

namespace Revizor_Service.Application.Interface;

public interface IFacilityRepository
{
    void DeleteAsync(Facility facility);
    Task<Facility?> GetByIdAsync(Guid id, CancellationToken ct);
    Task AddAsync(Facility dto, CancellationToken ct);
    Task SaveChangesAsync(CancellationToken ct);
    Task<List<Facility>> GetAllAsync(CancellationToken ct);
}
