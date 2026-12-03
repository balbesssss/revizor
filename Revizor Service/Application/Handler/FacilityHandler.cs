using Revizor_Service.Domain.Entity;
using Revizor_Service.DTO;
using Revizor_Service.Application.Interface;

namespace Revizor_Service.Application.Handler;

public class FacilityHandler(IFacilityRepository repo)
{
    public async Task<List<Facility>?> GetAllAsync(CancellationToken ct)
    {
        return await repo.GetAllAsync(ct);
    }

    public async Task CreateAsync(CreateFacility dto, CancellationToken ct)
    {
        var facility = new Facility(dto.Title, dto.Location);
        await repo.AddAsync(facility,ct);
    }

    public async Task UpdateAsync(Guid id, PatchFacility dto, CancellationToken ct)
    {
        var facility = await repo.GetByIdAsync(id, ct);
        if (facility == null) return;
        facility.Update(dto.Title, dto.Location);
        await repo.SaveChangesAsync(ct);
    } 

    public async Task<Facility?> GetByIdAsync(Guid id,CancellationToken ct)
    {
        var facility = await repo.GetByIdAsync(id, ct);
        return facility;
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct)
    {
        var facility = await repo.GetByIdAsync(id,ct);
        if (facility == null) return;
        repo.DeleteAsync(facility);
        await repo.SaveChangesAsync(ct);
    } 
}
