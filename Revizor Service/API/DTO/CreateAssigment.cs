namespace Revizor_Service.DTO;

public record CreateAssigment
(
    Guid PlanId,
    Guid FacilityId,
    DateTime PassAt, 
    Guid PassById,
    Guid? ResponsiblePersonId = null
);
