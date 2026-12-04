namespace Revizor_Service.Application.Command.Security;

public record LoginCommand
(
    string FirstName,
    string SecondName,
    string LastName,
    string Password 
);
