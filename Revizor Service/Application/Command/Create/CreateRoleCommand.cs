using System.ComponentModel.DataAnnotations;

namespace Revizor_Service.Application.Command.Create;

public record CreateRoleCommand
(
    [StringLength(40, MinimumLength = 5)]
    string Name
);

