using System.ComponentModel.DataAnnotations;

namespace Revizor_Service.Application.Command.Create;

public record CreateRecordCommand
(
    Guid PlanAssigmentId,
    TimeOnly EndAt,
    Guid? UserId,
    [Range(0, float.MaxValue)]
    float PassageWay
);
