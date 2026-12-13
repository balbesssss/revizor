using ClosedXML.Excel;
using Revizor_Service.Application.Interface;
using Revizor_Service.Application.Response;

namespace Revizor_Service.Infrastructure.ReportDocument;

public class ExcelReportsServices(IConfiguration cfg) : IReportService
{
    private readonly string _folderReports = cfg["folderReports"]!;

    public string CreateDocumentReportAdmin(Dictionary<string, List<RecordItem>> recordsByUser, DateTime reportDate)
    {
        using var workbook = new XLWorkbook();
        foreach (var pair in recordsByUser)
        {
            var worksheet = workbook.Worksheets.Add($"{pair.Key}");
            worksheet.Cell("A1").Value = reportDate.ToString("dd.MM.yyyy");

            worksheet.Range("A2:G2").Merge();
            worksheet.Cell("A2").Value = pair.Key.ToString();
            worksheet.Cell("A3").Value = "Наименование объекта";
            worksheet.Cell("B3").Value = "Время";
            worksheet.Cell("C3").Value = "Общее";
            worksheet.Cell("D3").Value = "Ночные";
            worksheet.Cell("E3").Value = "Проезд";

            for (var i = 0; i < pair.Value.Count; i++)
            {
                worksheet.Cell($"A{i + 4}").Value = $"{pair.Value[i].FacilityTitle} {pair.Value[i].FacilityLocation}";
                worksheet.Cell($"B{i + 4}").Value = $"{pair.Value[i].StartAt.ToString("HH:mm:ss")} - {pair.Value[i].EndAt.ToString("HH:mm:ss")}";
                worksheet.Cell($"C{i + 4}").Value = pair.Value[i].TotalFormatted;
                worksheet.Cell($"D{i + 4}").Value = pair.Value[i].NightHours;
                worksheet.Cell($"E{i + 4}").Value = pair.Value[i].PassegeWay;
            }
        }
        var folder = Path.Combine(_folderReports, "Admin");
        var filePath = Path.Combine(folder, $"{reportDate.Month}_{reportDate.Year}.xlsx");
        try
        {
            workbook.SaveAs(filePath);
            return filePath;
        }
        catch
        {
            throw new Exception("something problem");
        }

    }

    public string CreateDocumentReportRevizor(string userNameInitials, List<RecordItem> records, DateTime reportDate)
    {
        using var workbook = new XLWorkbook();

        var worksheet = workbook.AddWorksheet(userNameInitials);

        worksheet.Range("A2:G2").Merge();
        worksheet.Cell("A2").Value = userNameInitials;
        worksheet.Cell("A3").Value = "Дата";
        worksheet.Cell("B3").Value = "Наименование объекта";
        worksheet.Cell("C3").Value = "Время";
        worksheet.Cell("D3").Value = "Общее";
        worksheet.Cell("E3").Value = "Ночные";
        worksheet.Cell("F3").Value = "Проезд";
        for (int i = 0; i < records.Count; i++)
        {
            worksheet.Cell($"A{i + 4}").Value = records[i].CreatedAt.ToString("dd.MM.yyyy HH:mm:ss");
            worksheet.Cell($"B{i + 4}").Value = $"{records[i].FacilityTitle} {records[i].FacilityLocation}";
            worksheet.Cell($"C{i + 4}").Value = $"{records[i].StartAt} - {records[i].EndAt}";
            worksheet.Cell($"D{i + 4}").Value = (records[i].EndAt.ToTimeSpan() - records[i].StartAt.ToTimeSpan()).ToString(@"hh\:mm\:ss");
            worksheet.Cell($"E{i + 4}").Value = records[i].NightHours;
            worksheet.Cell($"F{i + 4}").Value = records[i].PassegeWay;
        }
        var folder = Path.Combine(_folderReports, "Revizor");
        Directory.CreateDirectory(folder);
        var filePath = Path.Combine(folder, $"{userNameInitials}_{reportDate.Month}_{reportDate.Year}.xlsx");
        workbook.SaveAs(filePath);

        return filePath;
    }
}