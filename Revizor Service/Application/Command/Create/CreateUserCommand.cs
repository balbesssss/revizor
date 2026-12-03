namespace Revizor_Service.Application.Command.Create;

public record CreateUserCommand
(
    string FirstName,    
    string SecondName,
    string LastName,    
    int RoleId, 
    string Password 
);