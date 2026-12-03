namespace Revizor_Service.Application.Command.Update;

public record RecordUpdate(
    Guid? PlanAssigmentId = null,
    TimeOnly? EndAt = null,
    float? PassageWay = null
);
