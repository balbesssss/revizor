namespace Revizor_Service.Application.Command.Create;

public record CreatePlanAssigmentCommand
(
    Guid PlanId, 
    Guid FacilityId, 
    DateTime PassAt, 
    Guid PassById, 
    Guid? ResponsiblePersonId = null
);
