using System.ComponentModel.DataAnnotations;

namespace Revizor_Service.Application.Command.Update;

public record PlanUpdate
(
    [StringLength(50, MinimumLength = 10)]
    string? Name = null, 
    DateOnly? PeriodStart = null, 
    DateOnly? PeriodEnd = null
);