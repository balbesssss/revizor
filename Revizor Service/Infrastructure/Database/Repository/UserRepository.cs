using Revizor_Service.Application.Interface;
using Revizor_Service.Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Revizor_Service.Application.Response;
using Revizor_Service.Application.Command.Security;

namespace Revizor_Service.Infrastructure.Database.Repository;

public class UserRepository(AppDbContext db) : IUserRepository
{
    public async Task AddAsync(User user, CancellationToken ct)
    {
        await db.AddAsync(user, ct);
    }

    public Task<User?> GetUserToLogin(LoginCommand dto, CancellationToken ct)
    {
        return db.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => 
                u.FirstName == dto.FirstName.Trim() &&
                u.SecondName == dto.SecondName.Trim() && 
                u.LastName == dto.LastName.Trim(), ct);
    }

    public Task<User?> GetUserByRefreshToken(string hashRefreshToken, CancellationToken ct)
    {
        return db.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.RefreshToken == hashRefreshToken, ct);
    }

    public void DeleteAsync(User user)
    {
        db.Remove(user);
    }

    public async Task<PagedResults<UserResponse>> GetAllAsync(
        int page,
        int pageSize, 
        string? search, 
        string? sortBy, 
        bool desc, 
        CancellationToken ct)
    {
        IQueryable<User> query = db.Users.AsNoTracking().Include(u => u.Role);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            query = query.Where(u => (u.SecondName + " " + u.FirstName + " " + u.LastName).ToLower().Contains(s));
        }

        query = sortBy?.ToLower() switch
        {
            "name" => desc ? query.OrderByDescending(u => u.SecondName) : query.OrderBy(u => u.SecondName),
            "role" => desc ? query.OrderByDescending(u => u.Role!.Name) : query.OrderBy(u => u.Role!.Name),
            "createdAt" => desc ? query.OrderByDescending(u => u.CreatedAt) : query.OrderBy(u => u.CreatedAt),
            _ => query.OrderBy(u => u.CreatedAt)
        };

        var totalCount = await query.CountAsync(ct);

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(u => new UserResponse
            {
                Id = u.Id,
                FullName = u.GetFullName(),
                Role = u.Role!.Name,
                CreatedAt = u.CreatedAt, 
                IsActive = u.IsActive
            })
            .ToListAsync(ct);

        return new()
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
            HasNextPage = page * pageSize < totalCount,
            HasPreviousPage = page > 1
        };
    }

    public Task<User?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        return db.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Id == id, ct);
    }

    public async Task SaveChangesAsync(CancellationToken ct)
    {
        await db.SaveChangesAsync(ct);
    }
}
