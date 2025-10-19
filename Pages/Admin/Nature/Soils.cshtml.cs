using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Tree.Models;

namespace Tree.Pages.Admin;

public class SoilsModel : PageModel
{
    private readonly TreeContext _context;
    public SoilsModel(TreeContext context) => _context = context;

    public List<Soiltype> Soils { get; set; } = new();

    [BindProperty]
    public Soiltype NewSoil { get; set; } = new();

    public void OnGet()
    {
        Soils = _context.Soiltypes.OrderBy(s => s.Name).ToList();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        if (NewSoil.Soiltypeid == 0)
        {
            _context.Soiltypes.Add(NewSoil);
            TempData["SuccessMessage"] = "🌱 Đã thêm loại đất!";
        }
        else
        {
            var existing = await _context.Soiltypes.FindAsync(NewSoil.Soiltypeid);
            if (existing != null)
            {
                existing.Name = NewSoil.Name;
                existing.Description = NewSoil.Description;
                TempData["SuccessMessage"] = "✏️ Đã cập nhật loại đất!";
            }
        }
        await _context.SaveChangesAsync();
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostUpdateAsync(int SoilTypeID, string Name, string? Description)
    {
        var soil = await _context.Soiltypes.FindAsync(SoilTypeID);
        if (soil != null)
        {
            soil.Name = Name;
            soil.Description = Description;
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "✏️ Đã sửa loại đất!";
        }
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var soil = await _context.Soiltypes.FindAsync(id);
        if (soil != null)
        {
            try
            {
                _context.Soiltypes.Remove(soil);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "🗑️ Đã xóa loại đất!";
            }
            catch
            {
                TempData["ErrorMessage"] = "⚠️ Không thể xóa vì loại đất này đang được sử dụng!";
            }
        }
        return RedirectToPage();
    }
}
