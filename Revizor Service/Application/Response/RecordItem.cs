namespace Revizor_Service.Application.Response;

public class RecordItem
{
    public DateTime CreatedAt {get;set;}
    public required string FacilityTitle { get; set; }
    public required string FacilityLocation { get; set; }
    public TimeOnly StartAt { get; set; }
    public TimeOnly EndAt { get; set; }
    public float PassegeWay {get;set;}
}