using Revizor_Service.Domain.Entity;
using Revizor_Service.Application.Interface;
using Revizor_Service.Application.Command.Create;
using Revizor_Service.Application.Command.Update;
using Revizor_Service.Application.Response;

namespace Revizor_Service.Application.Handler;

public class RecordHandler(IRecordRepoitory repoRecord, IPlanAssigmentRepoitory repoAssigment, ICurrentUserService service)
{
    public async Task<Guid> CreateAsync(CreateRecordCommand dto, CancellationToken ct)
    {

        Guid targetUserId;
        if (service.IsAdmin)
        {
            if (dto.UserId is null)
                throw new ArgumentException("userId is null");
            targetUserId = dto.UserId.Value;
        }
        else
        {
            targetUserId = service.UserId;
        }

        var assigment = await repoAssigment
            .GetByAssigmentIdAndTargetUserAsync(dto.PlanAssigmentId, targetUserId, ct) ?? 
            throw new KeyNotFoundException("assigment is empty");

        var existRecord = await repoRecord.ExistRecordByAssigmentId(assigment.Id, ct);
        if (existRecord) throw new KeyNotFoundException("record is already exists");

        var record = new Record(assigment.Id, dto.EndAt, dto.PassageWay);
        await repoRecord.AddAsync(record, ct);

        assigment.IsDone = true;
        await repoAssigment.SaveChangesAsync(ct);
        
        return record.Id;
    }
    public async Task UpdateAsync(Guid id, RecordUpdate dto, CancellationToken ct)
    {
        var record = await repoRecord.GetByIdAsync(id, ct) ?? throw new KeyNotFoundException("record not found");
        record.Update(dto.PlanAssigmentId, dto.EndAt, dto.PassageWay);
        await repoRecord.SaveChangesAsync(ct);
    }
    public async Task<RecordResponse?> GetByIdASync(Guid id, CancellationToken ct)
    {
        var assigmentId = await repoAssigment.GetByIdAsync(id, ct) ?? throw new KeyNotFoundException("assigment not found");
        return await repoRecord.GetRecordByAssigment(assigmentId ,ct);
    }
}
