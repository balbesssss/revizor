using ClosedXML.Excel;
using iText.IO.Font;
using iText.Kernel.Font;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using Revizor_Service.Application.Interface;
using Revizor_Service.Application.Response;

namespace Revizor_Service.Infrastructure.ExportPlan;

public class PlanExportService : IPlanExportService
{
    private static readonly string fileName = $"plan_{DateTime.UtcNow:yyyy_MM_dd}";
    public ExportedFile ExportAssigments(DataCurrentPlanOfAssigment data, string format)
    {
        return format switch
        {
            "xlsx" => BuildExcel(data),
            "pdf" => BuildPDF(data),
            "txt" => BuildTxt(data),
            _ => throw new ArgumentException("incorrent format")
        };
    }

    private static ExportedFile BuildExcel(DataCurrentPlanOfAssigment data)
    {
        using var workbook = new XLWorkbook();
        var sheet = workbook.Worksheets.Add("План назначений");

        sheet.Cell("A1").Value = $"План: {data.NamePlan}";
        sheet.Cell("A3").Value = "Объект";
        sheet.Cell("B3").Value = "Адрес";
        sheet.Cell("C3").Value = "Время";
        sheet.Cell("D3").Value = "Ревизоры";
        sheet.Cell("E3").Value = "Ответственный";

        for (var i = 0; i < data.Assigments.Count; i++)
        {
            var item = data.Assigments[i];
            var row = i + 4;
            sheet.Cell($"A{row}").Value = item.FacilityTitle;
            sheet.Cell($"B{row}").Value = item.FacilityLocation;
            sheet.Cell($"C{row}").Value = item.PassAt.ToString("dd.MM.yyyy HH:mm");
            sheet.Cell($"D{row}").Value = string.Join(", ", item.Revizors.Select(r => r.FullName));
            sheet.Cell($"E{row}").Value = item.ResponsiblePerson?.FullName ?? "-";
        }

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);

        return new ExportedFile(
            stream.ToArray(),
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"{fileName}.xlsx");
    }

    private static ExportedFile BuildPDF(DataCurrentPlanOfAssigment data)
    {   
        using var stream = new MemoryStream();
        using (var writer = new PdfWriter(stream))
        using (var pdf = new PdfDocument(writer))
        using (var document = new Document(pdf))
        {
            string fontPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "fonts", "arialmt.ttf");
            PdfFont font = PdfFontFactory.CreateFont(fontPath, PdfEncodings.IDENTITY_H, PdfFontFactory.EmbeddingStrategy.FORCE_EMBEDDED);

            document.Add(new Paragraph(data.NamePlan)
                .SetTextAlignment(TextAlignment.CENTER)
                .SetFontSize(20)
                .SetFont(font));

            var table = new Table(5);
            
            table.AddHeaderCell(new Cell().Add(new Paragraph("Наименование").SetFont(font)));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Расположение").SetFont(font)));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Время").SetFont(font)));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Ревизоры").SetFont(font)));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Ответственный").SetFont(font)));

            foreach (var item in data.Assigments)
            {
                table.AddCell(new Cell().Add(new Paragraph(item.FacilityTitle ?? "—").SetFont(font)));
                table.AddCell(new Cell().Add(new Paragraph(item.FacilityLocation ?? "—").SetFont(font)));
                table.AddCell(new Cell().Add(new Paragraph(item.PassAt.ToString("dd.MM.yyyy HH:mm:ss")).SetFont(font)));
                table.AddCell(new Cell().Add(new Paragraph(string.Join(" | ", item.Revizors.Select(r => r.FullName))).SetFont(font)));
                table.AddCell(new Cell().Add(new Paragraph(item.ResponsiblePerson?.FullName ?? "Не назначен").SetFont(font)));
            }
            document.Add(table);
        }

        return new ExportedFile(
            stream.ToArray(),
            "application/pdf",
            $"{fileName}.pdf");
    }

    private static ExportedFile BuildTxt(DataCurrentPlanOfAssigment data)
    {
        using var stream = new MemoryStream();

        using (var writer = new StreamWriter(stream))
        {
            writer.Write(data.NamePlan);
            writer.WriteLine("Title | location | Time | revizor | responsible");
            for (int i = 0; i < data.Assigments.Count; i++)
            {
                writer.Write(data.Assigments[i].FacilityTitle);
                writer.Write("|");
                writer.Write(data.Assigments[i].FacilityLocation);
                writer.Write("|");
                writer.Write(data.Assigments[i].PassAt);
                writer.Write("|");
                writer.Write(string.Join("* ", data.Assigments[i].Revizors.Select(a => a.FullName)));
                writer.Write("|");
                writer.Write(data.Assigments[i].ResponsiblePerson!.FullName);
                writer.WriteLine();
            }
        }

        return new(stream.ToArray(), "text/csv", $"{fileName}.txt");
    }
}
