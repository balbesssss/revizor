namespace Revizor_Service.Application.Response;

public record CurrentUser(
    Guid Id, 
    string FirstName, 
    string SecondName, 
    string LastName,
    string Role,
    DateTime CreatedAt
);
