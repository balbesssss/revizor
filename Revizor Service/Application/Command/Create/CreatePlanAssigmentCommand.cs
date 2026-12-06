namespace Revizor_Service.Application.Command.Create;

public record CreatePlanAssigmentCommand
(
    Guid FacilityId,
    DateTime PassAt,
    Guid PassById,
    Guid? ResponsiblePersonId = null
);
