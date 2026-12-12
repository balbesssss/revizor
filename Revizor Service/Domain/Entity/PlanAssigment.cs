namespace Revizor_Service.Domain.Entity;

public class PlanAssigment
{
    public Guid Id { get; private set; }
    public Guid PlanId { get; private set; }
    public Plan? Plan { get; private set; }
    public Guid FacilityId { get; private set; }
    public Facility? Facility { get; private set; }
    public DateTime PassAt { get; private set; }
    public Guid PassById { get; private set; }
    public User? PassBy { get; private set; }
    public Guid? ResponsiblePersonId { get; private set; } = null;
    public User? ResponsiblePerson { get; private set; }
    public bool IsDone {get;set;} = false;
    private PlanAssigment() { }

    public PlanAssigment(Guid planId, Guid facilityId, DateTime passAt, Guid passById, Guid? responsiblePersonId = null)
    {
        PlanId = planId; FacilityId = facilityId; PassAt = passAt;
        PassById = passById; ResponsiblePersonId = responsiblePersonId;
    }

    public void Update(Guid? planId, Guid? facilityId, DateTime? passAt, Guid? passById, Guid? responsiblePersonId)
    {
        if (planId != null) PlanId = (Guid)planId;
        if (facilityId != null) FacilityId = (Guid)facilityId;
        if (passAt != null) PassAt = (DateTime)passAt;
        if (passById != null) PassById = (Guid)passById;
        if (responsiblePersonId != null) ResponsiblePersonId = responsiblePersonId;
    }
}