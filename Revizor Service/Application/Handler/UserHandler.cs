using Revizor_Service.Application.Interface;
using Revizor_Service.Domain.Entity;
using Revizor_Service.Application.Command.Create;
using Revizor_Service.Application.Command.Update;
using Revizor_Service.Application.Response;

namespace Revizor_Service.Application.Handler;

public class UserHandler(IUserRepository repo, IPasswordHasher hasher)
{
    public async Task<Guid> CreateAsync(CreateUserCommand dto, CancellationToken ct)
    {
        var user = new User(dto.FirstName.Trim(), dto.SecondName.Trim(), dto.LastName.Trim(), dto.RoleId);
        var hashPassword = hasher.Hash(dto.Password.Trim());
        user.SetPassword(hashPassword);
        await repo.AddAsync(user, ct);
        await repo.SaveChangesAsync(ct);
        return user.Id;
    }

    public Task<User?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        return repo.GetByIdAsync(id, ct);
    }

    public async Task<UserResponse?> GetUserResponseById(Guid userId, CancellationToken ct)
    {
        var user = await GetByIdAsync(userId, ct) ?? throw new KeyNotFoundException("user not found");
        return new UserResponse()
        {
            Id = user.Id,
            FullName = user.GetFullName(),
            Role = user.Role!.Name,
            CreatedAt = user.CreatedAt,
            IsActive = user.IsActive
        };
    }

    public async Task UpdateAsync(Guid id, UserUpdate dto, CancellationToken ct)
    {
        var user = await GetByIdAsync(id, ct) ?? throw new KeyNotFoundException("user not found");
        user.Update(dto.FirstName, dto.SecondName, dto.LastName, dto.RoleId);
        await repo.SaveChangesAsync(ct);
    }

    public Task<PagedResults<UserResponse>> GetAllAsync
    (
        int page,
        int pageSize,
        string? search,
        string? sortBy,
        bool desc,
        CancellationToken ct
    )
    {
        return repo.GetAllAsync(page, pageSize, search, sortBy, desc, ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct)
    {
        var user = await GetByIdAsync(id, ct) ?? throw new KeyNotFoundException("user not found");
        repo.DeleteAsync(user);
        await repo.SaveChangesAsync(ct);
    }

    public async Task ArchiveUser(Guid id, CancellationToken ct)
    {
        var user = await GetByIdAsync(id, ct) ?? throw new KeyNotFoundException("user not found");
        user.Archive();
        await repo.SaveChangesAsync(ct);
    }

    public async Task UnarchiveUser(Guid id, CancellationToken ct)
    {
        var user = await GetByIdAsync(id, ct) ?? throw new KeyNotFoundException("user not found");
        user.Unarchive();
        await repo.SaveChangesAsync(ct);
    }

    public async Task UpdateRefreshData(Guid userId, string refreshData, DateTime refreshExpires, CancellationToken ct)
    {
        var user = await GetByIdAsync(userId, ct) ?? throw new KeyNotFoundException("user not found");
        user.UpdateRefreshData(refreshData, refreshExpires);
        await repo.SaveChangesAsync(ct);
    }

    public async Task RevokeRefresh(Guid userId, CancellationToken ct)
    {
        var user = await GetByIdAsync(userId, ct) ?? throw new KeyNotFoundException("user not found");
        user.RevokeRefresh();
        await repo.SaveChangesAsync(ct);
    }
}
