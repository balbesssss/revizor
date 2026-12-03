using Revizor_Service.Domain.Entity;
using Revizor_Service.Application.Interface;
using Revizor_Service.Application.Command.Create;
using Revizor_Service.Application.Command.Update;

namespace Revizor_Service.Application.Handler;

public class RecordHandler(IRecordRepoitory repoRecord, IPlanAssigmentRepoitory repoAssigment, ICurrentUserService service)
{
    public async Task CreateAsync(CreateRecordCommand dto, CancellationToken ct)
    {
        
        Guid targetUserId;
        if (service.IsAdmin)
        {
            if (dto.UserId is null)
                return;
            targetUserId = dto.UserId.Value;
        }
        else
        {
            targetUserId = service.UserId;
        }
        
        var assigment = await repoAssigment.GetByAssigmentIdAndTargetUserAsync(dto.PlanAssigmentId, targetUserId, ct);
        if (assigment == null) return;
        
        var existRecord = await repoRecord.ExistRecordByAssigmentId(assigment.Id, ct);
        if (existRecord) return;

        var record = new Record(assigment.Id, dto.EndAt, dto.PassageWay);
        await repoRecord.AddAsync(record,ct);
        await repoRecord.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Guid id, RecordUpdate dto, CancellationToken ct)
    {
        var record = await repoRecord.GetByIdAsync(id, ct);
        if (record == null) return;
        record.Update(dto.PlanAssigmentId, dto.EndAt, dto.PassageWay);
        await repoRecord.SaveChangesAsync(ct);
    } 
}
