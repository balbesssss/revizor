using Revizor_Service.Domain.Entity;
using Revizor_Service.Application.Interface;
using Revizor_Service.Application.Command.Create;
using Revizor_Service.Application.Command.Update;
using Revizor_Service.Application.Response;

namespace Revizor_Service.Application.Handler;

public class FacilityHandler(IFacilityRepository repo)
{
    public Task<List<Facility>> GetAllAsync(CancellationToken ct)
        => repo.GetAllAsync(ct);
    
    public async Task<PagedResults<Facility>> GetPagedResultsAsync
    (
        int page,
        int pageSize,
        string? search,
        string? sortBy,
        bool desc,
        CancellationToken ct
    )
    {
        var (items, totalCount) = await repo.GetPagedFacility(ct, page, pageSize, search, sortBy, desc);

        return new() 
        {
            Items = items, 
            Page = page, 
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = (int)Math.Ceiling(totalCount/(double)pageSize),
            HasNextPage = page * pageSize < totalCount,
            HasPreviousPage = page > 1
        };   
    }

    public async Task CreateAsync(CreateFacilityCommand dto, CancellationToken ct)
    {
        var facility = new Facility(dto.Title.Trim(), dto.Location.Trim());
        await repo.AddAsync(facility, ct);
        await repo.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Guid id, FacilityUpdate dto, CancellationToken ct)
    {
        var facility = await repo.GetByIdAsync(id, ct) ?? throw new KeyNotFoundException("facility not found");
        facility.Update(dto.Title, dto.Location);
        await repo.SaveChangesAsync(ct);
    }

    public Task<Facility?> GetByIdAsync(Guid id, CancellationToken ct)
        => repo.GetByIdAsync(id, ct);
    

    public async Task DeleteAsync(Guid id, CancellationToken ct)
    {
        var facility = await repo.GetByIdAsync(id, ct) ?? throw new KeyNotFoundException("facility not found");
        repo.DeleteAsync(facility);
        await repo.SaveChangesAsync(ct);
    }
}
