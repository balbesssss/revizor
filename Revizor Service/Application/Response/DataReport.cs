namespace Revizor_Service.Application.Response;

public class DataReportWithRecords
{
    public Guid Id { get; set; }
    public required string FullName { get; set; }
    public required List<RecordItem> Resords { get; set; }
}

