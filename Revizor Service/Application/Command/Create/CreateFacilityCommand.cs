using System.ComponentModel.DataAnnotations;

namespace Revizor_Service.Application.Command.Create;

public record CreateFacilityCommand
(
    [Required, StringLength(100, MinimumLength = 6)]
    string Title,

    [Required, StringLength(150, MinimumLength = 10)]
    string Location
);
