namespace Revizor_Service.Application.Response;

public class UserResponse
{
    public Guid Id { get; set; }
    public required string FullName { get; set; }
    public required string Role { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsActive {get;set;}
}
