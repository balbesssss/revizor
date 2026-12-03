namespace Revizor_Service.Application.Command.Create;

public record CreatePlanCommand(string Name, Guid CreatedById, DateOnly PeriodStart, DateOnly? PeriodEnd);
