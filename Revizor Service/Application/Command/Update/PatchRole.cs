using System.ComponentModel.DataAnnotations;

namespace Revizor_Service.Application.DTO;

public record RoleUpdate
(
    [Required, StringLength(40, MinimumLength = 5)]
    string Name
);
