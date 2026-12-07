using System.ComponentModel.DataAnnotations;

namespace Revizor_Service.Application.Command.Update;

public record FacilityUpdate
(
    [StringLength(100, MinimumLength = 3)]
    string? Title = null,

    [StringLength(150, MinimumLength = 10)]
    string? Location = null
);