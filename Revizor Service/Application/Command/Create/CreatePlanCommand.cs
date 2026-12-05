using System.ComponentModel.DataAnnotations;

namespace Revizor_Service.Application.Command.Create;

public record CreatePlanCommand(    
    [StringLength(50, MinimumLength = 10)]
    string Name,
    
    DateOnly PeriodStart,
    DateOnly? PeriodEnd
);
