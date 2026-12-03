namespace Revizor_Service.Application.Command.Update;

public record PlanUpdate(string? Name = null, DateOnly? PeriodStart = null, DateOnly? PeriodEnd = null);