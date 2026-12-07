namespace Revizor_Service.Application.Command.Update;

public record PlanAssigmentUpdate
(
    Guid? PlanId = null, 
    Guid? FacilityId = null, 
    DateTime? PassAt = null, 
    Guid? PassById = null, 
    Guid? ResponsiblePersonId = null
);