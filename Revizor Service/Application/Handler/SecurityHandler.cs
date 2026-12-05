using Revizor_Service.Application.Command.Security;
using Revizor_Service.Application.Interface;
using Revizor_Service.Application.Response;

namespace Revizor_Service.Application.Handler;

public class SecurityHandler(
    IUserRepository repoUser,
    IJwtProvider jwt, 
    IPasswordHasher hasher,
    IRefreshTokenProvider refreshTokenProvider,
    ICurrentUserService currentUserService
)
{
    public async Task<AuthData> Login (LoginCommand dto, CancellationToken ct)
    {
        var user = await repoUser.GetUserToLogin(dto,ct);
        if (user == null) throw new KeyNotFoundException("user not found");

        if (!hasher.Verify(dto.Password, user.Password)) throw new UnauthorizedAccessException("user not found");
        
        var newRefresh = refreshTokenProvider.GenerateRefreshToken();
        var newRefreshHash = refreshTokenProvider.HashRefreshToken(newRefresh);

        user.UpdateRefreshData(newRefreshHash, DateTime.UtcNow.AddDays(7));

        await repoUser.SaveChangesAsync(ct);

        return new AuthData(jwt.GenToken(user), newRefresh, (DateTime)user.RefreshExpireTime!);
    }

    public async Task<AuthData?> Refresh(string refreshToken, CancellationToken ct)
    {
        var refreshHash = refreshTokenProvider.HashRefreshToken(refreshToken);
            
        var user = await repoUser.GetUserByRefreshToken(refreshHash, ct);
        if (user==null) return null;

        if (user.RefreshExpireTime is null || user.RefreshExpireTime < DateTime.UtcNow) 
        {
            user.RevokeRefresh();
            await repoUser.SaveChangesAsync(ct);
            return null;
        }

        var newRefresh = refreshTokenProvider.GenerateRefreshToken();
        var newRefreshHash = refreshTokenProvider.HashRefreshToken(newRefresh);

        user.UpdateRefreshData(newRefreshHash, DateTime.UtcNow.AddDays(7));
        await repoUser.SaveChangesAsync(ct);
        return new AuthData(jwt.GenToken(user), newRefresh, (DateTime)user.RefreshExpireTime);
    }

    public async Task<CurrentUser> GetInfoOfCurrentUser(CancellationToken ct)
    {
        var user = await repoUser.GetByIdAsync(currentUserService.UserId,ct) ?? throw new UnauthorizedAccessException("user not found");

        return new CurrentUser(user.Id, user.FirstName, user.SecondName, user.LastName, user.Role!.Name, user.CreatedAt);
    }

    public async Task SetPassword(string password, CancellationToken ct)
    {
        var userId = currentUserService.UserId;

        var user = await repoUser.GetByIdAsync(userId, ct); 
        if (user == null) return;

        user.SetPassword(hasher.Hash(password));
        await repoUser.SaveChangesAsync(ct);
    }
}
