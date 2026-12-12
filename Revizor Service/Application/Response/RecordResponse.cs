namespace Revizor_Service.Application.Response;

public record RecordResponse
(
    Guid Id, Guid PlanAssigmentId, TimeOnly EndAt, float PassageWay
);
