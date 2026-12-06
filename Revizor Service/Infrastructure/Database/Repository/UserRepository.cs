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
        return db.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.FirstName == dto.FirstName && u.SecondName == dto.SecondName && u.LastName == dto.LastName, ct);
    }

    public Task<User?> GetUserByRefreshToken(string hashRefreshToken, CancellationToken ct)
    {
        return db.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.RefreshToken == hashRefreshToken, ct);
    }

    public void DeleteAsync(User user)
    {
        db.Remove(user);
    }

    public Task<List<UserResponse>> GetAllAsync(CancellationToken ct)
    {
        var users = db.Users
            .Include(u => u.Role)
            .AsNoTracking()
            .Select(u => new UserResponse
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
        return db.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Id == id, ct);
    }

    public async Task SaveChangesAsync(CancellationToken ct)
    {
        await db.SaveChangesAsync(ct);
    }
}
