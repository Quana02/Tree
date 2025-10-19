using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Tree.Models;
using Tree.Reports;
using GrapeCity.ActiveReports.Export.Pdf.Section;
using ClosedXML.Excel;

namespace Tree.Pages.Admin.Report;

public class OverviewModel : PageModel
{
    private readonly TreeContext _context;
    public OverviewModel(TreeContext context) => _context = context;

    [BindProperty(SupportsGet = true)] public DateTime? FromDate { get; set; }
    [BindProperty(SupportsGet = true)] public DateTime? ToDate { get; set; }
    [BindProperty(SupportsGet = true)][FromQuery] public List<string> SelectedCategories { get; set; } = new();

    public List<string> AllCategories { get; set; } = new();
    public List<string> MonthLabels { get; set; } = new();
    public List<int> MonthValues { get; set; } = new();
    public List<string> MonthNotes { get; set; } = new();
    public List<string> CategoryLabels { get; set; } = new();
    public List<int> CategoryValues { get; set; } = new();

    public async Task OnGetAsync()
    {
        await LoadChartDataAsync();
    }

    public async Task<IActionResult> OnGetExportPdf()
    {
        await LoadChartDataAsync();

        if (!MonthLabels.Any() && !CategoryLabels.Any())
            return Content("Không có dữ liệu để xuất báo cáo PDF.");

        var report = new OverviewReport(MonthLabels, MonthValues, CategoryLabels, CategoryValues, MonthNotes);
        report.Run();

        var stream = new MemoryStream();
        var pdfExport = new PdfExport();
        pdfExport.Export(report.Document, stream);
        stream.Position = 0;

        return File(stream.ToArray(), "application/pdf", "baocao_tongquan.pdf");
    }

    public async Task<IActionResult> OnGetExportExcel()
    {
        await LoadChartDataAsync();

        if (!MonthLabels.Any() && !CategoryLabels.Any())
            return Content("Không có dữ liệu để xuất báo cáo Excel.");

        using var workbook = new XLWorkbook();
        var sheet = workbook.Worksheets.Add("Tổng quan");

        sheet.Cell(1, 1).Value = "Tháng";
        sheet.Cell(1, 2).Value = "Số lượng cây";
        sheet.Cell(1, 3).Value = "Ghi chú";

        for (int i = 0; i < MonthLabels.Count; i++)
        {
            sheet.Cell(i + 2, 1).Value = MonthLabels[i];
            sheet.Cell(i + 2, 2).Value = MonthValues[i];
            sheet.Cell(i + 2, 3).Value = MonthNotes[i];
        }

        sheet.Cell(MonthLabels.Count + 3, 1).Value = "Loại cây";
        sheet.Cell(MonthLabels.Count + 3, 2).Value = "Số lượng";

        for (int i = 0; i < CategoryLabels.Count; i++)
        {
            sheet.Cell(MonthLabels.Count + 4 + i, 1).Value = CategoryLabels[i];
            sheet.Cell(MonthLabels.Count + 4 + i, 2).Value = CategoryValues[i];
        }

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        stream.Position = 0;

        return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "baocao_tongquan.xlsx");
    }

    private async Task LoadChartDataAsync()
    {
        AllCategories = await _context.Categories.Select(c => c.Name).ToListAsync();
        var activeCategories = SelectedCategories.Any() ? SelectedCategories : AllCategories;

        MonthLabels = new();
        MonthValues = new();
        MonthNotes = new();
        CategoryLabels = new();
        CategoryValues = new();

        var recentMonths = Enumerable.Range(0, 6)
            .Select(i => DateTime.Now.AddMonths(-i))
            .OrderBy(d => d)
            .ToList();

        foreach (var month in recentMonths)
        {
            var start = new DateTime(month.Year, month.Month, 1);
            var isCurrentMonth = month.Month == DateTime.Now.Month && month.Year == DateTime.Now.Year;
            var end = isCurrentMonth ? DateTime.Now : start.AddMonths(1).AddDays(-1);

            var query = _context.Plants
                .Include(p => p.Category)
                .Where(p => p.Createdat >= start && p.Createdat <= end &&
                            p.Category != null && activeCategories.Contains(p.Category.Name));

            MonthLabels.Add($"{month:MM/yyyy}");
            MonthValues.Add(await query.CountAsync());
            MonthNotes.Add(isCurrentMonth ? $"(đến ngày {DateTime.Now:dd/MM/yyyy})" : "");
        }

        var categoryQuery = _context.Plants
            .Include(p => p.Category)
            .Where(p => p.Category != null && activeCategories.Contains(p.Category.Name));

        if (FromDate.HasValue)
            categoryQuery = categoryQuery.Where(p => p.Createdat >= FromDate.Value);
        if (ToDate.HasValue)
            categoryQuery = categoryQuery.Where(p => p.Createdat <= ToDate.Value);

        var grouped = await categoryQuery
            .GroupBy(p => p.Category.Name)
            .Select(g => new { Name = g.Key, Count = g.Count() })
            .ToListAsync();

        foreach (var item in grouped)
        {
            CategoryLabels.Add(item.Name);
            CategoryValues.Add(item.Count);
        }
    }
}