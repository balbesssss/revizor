namespace Revizor_Service.Application.Response;

public class DataReportToFront
{
    public Guid Id { get; set; }
    public Guid PlanId { get; set; }
    public required string Name { get; set; }
    public DateOnly PeriodStart { get; set; }
    public DateOnly PeriodEnd { get; set; }
}