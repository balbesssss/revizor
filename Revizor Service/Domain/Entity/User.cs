namespace Revizor_Service.Domain.Entity;

public class User
{
    public Guid Id { get; private set; }
    public string FirstName { get; private set; }
    public string SecondName { get; private set; }
    public string LastName { get; private set; }
    public int RoleId { get; private set; }
    public Role? Role { get; private set; }
    public string Password { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public string? RefreshToken { get; private set; }
    public DateTime? RefreshExpireTime { get; private set; }
    public bool IsActive { get; private set; } = true;
    public User
    (
        string firstName, string secondName, string lastName,
        int roleId
    )
    {
        FirstName = firstName; SecondName = secondName; LastName = lastName;
        RoleId = roleId; CreatedAt = DateTime.UtcNow;
    }

    public void SetPassword(string password) => Password = password;

    public void ChangePassword(string password) => Password = password;

    public void Archive()
    {
        if (IsActive == true) throw new ArgumentException("user already archive");
        IsActive = true;
    }

    public void Unarchive()
    {
        if (IsActive == false) throw new ArgumentException("user already unarchive");
        IsActive = false;
    }

    public void UpdateRefreshData(string refreshToken, DateTime refreshExpire)
    {
        RefreshToken = refreshToken; RefreshExpireTime = refreshExpire;
    }

    public void RevokeRefresh()
    {
        RefreshToken = null;
        RefreshExpireTime = null;
    }

    public void Update(string? firstName, string? secondName, string? lastName, int? roleId)
    {
        if (firstName != null) FirstName = firstName;
        if (secondName != null) SecondName = secondName;
        if (lastName != null) LastName = lastName;
        if (roleId != null) RoleId = (int)roleId;
    }

    public string GetFullName() => $"{SecondName} {FirstName} {LastName}";
    public string GetInitialsFullName() => $"{SecondName} {FirstName[0]}. {LastName[0]}";
    public string GetFullNameForFileName() => $"{SecondName}_{FirstName}_{LastName}";
}
