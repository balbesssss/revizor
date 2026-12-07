using System.ComponentModel.DataAnnotations;

namespace Revizor_Service.Application.Command.Update;

public record RecordUpdate
(
    Guid? PlanAssigmentId = null,
    TimeOnly? EndAt = null,
    [Range(0,float.MaxValue)]
    float? PassageWay = null
);
