namespace Revizor_Service.Application.Response;

public class DataCurrentPlanOfAssigment
{
    public Guid PlanId { get; set; } 
    public required string NamePlan { get; set; }
    public required List<AssigmentItem> Assigments { get; set; }
}

public class AssigmentItem
{
    public Guid Id { get; set; }
    public Guid FacilityId { get; set; }
    public required string FacilityTitle { get; set; }
    public required string FacilityLocation { get; set; }
    public DateTime PassAt { get; set; }
    public required List<UserShort> Revizors { get; set; }
    public UserShort? ResponsiblePerson { get; set; }
    public bool IsDone {get;set;}
}