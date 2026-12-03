namespace Revizor_Service.Application.Command.Create;

public record CreatePlanAssigment(Guid PlanId, Guid FacilityId, DateTime PassAt, Guid PassById, Guid? ResponsiblePersonId = null);
