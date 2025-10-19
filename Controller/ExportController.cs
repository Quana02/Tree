using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tree.Models;
using ClosedXML.Excel;

namespace Tree.Controllers;

[Authorize] // ✅ Chỉ người đăng nhập mới được export
[Route("admin/export")]
public class ExportController : Controller
{
    private readonly TreeContext _context;
    public ExportController(TreeContext context) => _context = context;

    [HttpGet("plants")]
    public async Task<IActionResult> Plants(
        string? q,
        [FromQuery] List<int>? CategoryIds,
        [FromQuery] List<int>? ClimateIds,
        [FromQuery] List<int>? SoilTypeIds,
        [FromQuery] List<int>? SeasonCultivateIds,
        [FromQuery] List<int>? SeasonHarvestIds,
        [FromQuery] List<int>? GrowthCharacteristicIds,
        [FromQuery] List<int>? PestIds,
        [FromQuery] List<int>? FertilizerIds,
        [FromQuery] List<int>? UsageIds)
    {
        var query = _context.Plants
            .Include(p => p.Category)
            .Include(p => p.Plantclimates)
            .Include(p => p.Plantsoils)
            .Include(p => p.Plantcultivationseasons)
            .Include(p => p.Plantharvestseasons)
            .Include(p => p.Plantgrowths)
            .Include(p => p.Plantpests)
            .Include(p => p.Plantfertilizers)
            .Include(p => p.Plantusages)
            .AsQueryable();

        // --- Áp dụng các bộ lọc ---
        if (!string.IsNullOrWhiteSpace(q))
        {
            var keyword = q.ToLower();
            query = query.Where(p =>
                p.Commonname.ToLower().Contains(keyword) ||
                p.Scientificname.ToLower().Contains(keyword));
        }

        if (CategoryIds?.Any() == true)
            query = query.Where(p => p.Categoryid.HasValue && CategoryIds.Contains(p.Categoryid.Value));
        if (ClimateIds?.Any() == true)
            query = query.Where(p => p.Plantclimates.Any(c => c.Climateid.HasValue && ClimateIds.Contains(c.Climateid.Value)));
        if (SoilTypeIds?.Any() == true)
            query = query.Where(p => p.Plantsoils.Any(s => s.Soiltypeid.HasValue && SoilTypeIds.Contains(s.Soiltypeid.Value)));
        if (SeasonCultivateIds?.Any() == true)
            query = query.Where(p => p.Plantcultivationseasons.Any(s => s.Seasonid.HasValue && SeasonCultivateIds.Contains(s.Seasonid.Value)));
        if (SeasonHarvestIds?.Any() == true)
            query = query.Where(p => p.Plantharvestseasons.Any(s => s.Seasonid.HasValue && SeasonHarvestIds.Contains(s.Seasonid.Value)));
        if (GrowthCharacteristicIds?.Any() == true)
            query = query.Where(p => p.Plantgrowths.Any(g => g.Growthcharacteristicid.HasValue && GrowthCharacteristicIds.Contains(g.Growthcharacteristicid.Value)));
        if (PestIds?.Any() == true)
            query = query.Where(p => p.Plantpests.Any(pest => pest.Pestid.HasValue && PestIds.Contains(pest.Pestid.Value)));
        if (FertilizerIds?.Any() == true)
            query = query.Where(p => p.Plantfertilizers.Any(f => f.Fertilizerid.HasValue && FertilizerIds.Contains(f.Fertilizerid.Value)));
        if (UsageIds?.Any() == true)
            query = query.Where(p => p.Plantusages.Any(u => u.Usageid.HasValue && UsageIds.Contains(u.Usageid.Value)));

        var plants = await query.ToListAsync();

        using var workbook = new XLWorkbook();
        var ws = workbook.Worksheets.Add("Danh sách cây trồng");

        // Header
        ws.Cell(1, 1).Value = "STT";
        ws.Cell(1, 2).Value = "Loại cây";
        ws.Cell(1, 3).Value = "Tên thường gọi";
        ws.Cell(1, 4).Value = "Tên khoa học";
        ws.Cell(1, 5).Value = "Mô tả";

        var header = ws.Range(1, 1, 1, 5);
        header.Style.Font.Bold = true;
        header.Style.Fill.BackgroundColor = XLColor.LightGreen;
        header.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        header.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

        int row = 2, i = 1;
        foreach (var p in plants)
        {
            ws.Cell(row, 1).Value = i++;
            ws.Cell(row, 2).Value = p.Category?.Name ?? "Không xác định";
            ws.Cell(row, 3).Value = p.Commonname;
            ws.Cell(row, 4).Value = p.Scientificname;
            ws.Cell(row, 5).Value = p.Description;
            row++;
        }

        ws.Columns().AdjustToContents();
        ws.Rows().Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        ws.Rows().Height = 25;

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        stream.Position = 0;

        TempData["ExportSuccess"] = true;

        var fileName = $"DanhSachCayTrong_{DateTime.Now:yyyyMMdd_HHmm}.xlsx";
        return File(stream.ToArray(),
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    fileName);
    }
}
