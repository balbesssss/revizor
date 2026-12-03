using Revizor_Service.Application.Interface;
using Revizor_Service.Database;
using Revizor_Service.Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Revizor_Service.Responses;

namespace Revizor_Service.Infrastructure;

public class UserRepository(AppDbContext db) : IUserRepository
{
    public async Task AddAsync(User user, CancellationToken ct)
    {
        await db.AddAsync(user,ct);
    }

    public void DeleteAsync(User user)
    {
        db.Remove(user);
    }

    public Task<List<UserResponse>> GetAllAsync(CancellationToken ct)
    {
        var users = db.Users
            .Include(u=> u.Role)
            .AsNoTracking()
            .Select(u=> new UserResponse
            {
                Id = u.Id,
                FullName = u.GetFullName(),
                Role = u.Role!.Name,
                CreatedAt = u.CreatedAt
            }).ToListAsync(ct);
        return users;
    }

    public Task<User?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        return db.Users.FirstOrDefaultAsync(u=> u.Id == id, ct);
    }

    public async Task SaveChangesAsync(CancellationToken ct)
    {
        await db.SaveChangesAsync(ct);
    }
}
