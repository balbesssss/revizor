namespace Revizor_Service.Application.Command.Create;

public record CreateReportCommand(Guid UserId, Guid PlanId, string FileName, string FilePath);