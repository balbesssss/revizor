using Revizor_Service.Domain.Entity;
using Revizor_Service.Application.Interface;
using Revizor_Service.Application.Command.Create;
using Revizor_Service.Application.Command.Update;

namespace Revizor_Service.Application.Handler;

public class FacilityHandler(IFacilityRepository repo)
{
    public async Task<List<Facility>?> GetAllAsync(CancellationToken ct)
    {
        return await repo.GetAllAsync(ct);
    }

    public async Task CreateAsync(CreateFacilityCommand dto, CancellationToken ct)
    {
        var facility = new Facility(dto.Title.Trim(), dto.Location.Trim());
        await repo.AddAsync(facility, ct);
        await repo.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Guid id, FacilityUpdate dto, CancellationToken ct)
    {
        var facility = await repo.GetByIdAsync(id, ct);
        if (facility == null) return;
        facility.Update(dto.Title, dto.Location);
        await repo.SaveChangesAsync(ct);
    }

    public Task<Facility?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        return repo.GetByIdAsync(id, ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct)
    {
        var facility = await repo.GetByIdAsync(id, ct);
        if (facility == null) return;
        repo.DeleteAsync(facility);
        await repo.SaveChangesAsync(ct);
    }
}
