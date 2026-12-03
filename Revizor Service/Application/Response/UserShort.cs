namespace Revizor_Service.Application.Response;

public class UserShort
{
    public Guid Id { get; set; }
    public required string FullName { get; set; }
}