namespace Revizor_Service.Application.Command.Update;

public record UserUpdate (string? FirstName = null, string? SecondName = null, string? LastName = null, int? RoleId = null);
