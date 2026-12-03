namespace Revizor_Service.Application.Command.Create;

public record CreateRecordCommand
(
    Guid PlanAssigmentId,
    TimeOnly EndAt,
    Guid? UserId,
    float PassageWay
);
