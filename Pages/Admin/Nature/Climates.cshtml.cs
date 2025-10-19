using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Tree.Models;

namespace Tree.Pages.Admin;

public class ClimatesModel : PageModel
{
    private readonly TreeContext _context;
    public ClimatesModel(TreeContext context) => _context = context;

    public List<Climate> Climates { get; set; } = new();

    [BindProperty]
    public Climate NewClimate { get; set; } = new();

    public void OnGet()
    {
        Climates = _context.Climates.OrderBy(c => c.Name).ToList();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        if (NewClimate.Climateid == 0)
        {
            _context.Climates.Add(NewClimate);
            TempData["SuccessMessage"] = "🌤️ Đã thêm khí hậu!";
        }
        else
        {
            var existing = await _context.Climates.FindAsync(NewClimate.Climateid);
            if (existing != null)
            {
                existing.Name = NewClimate.Name;
                existing.Description = NewClimate.Description;
                TempData["SuccessMessage"] = "✏️ Đã cập nhật khí hậu!";
            }
        }
        await _context.SaveChangesAsync();
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostUpdateAsync(int Climateid, string Name, string? Description)
    {
        var climate = await _context.Climates.FindAsync(Climateid);
        if (climate != null)
        {
            climate.Name = Name;
            climate.Description = Description;
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "✏️ Đã sửa khí hậu!";
        }
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var climate = await _context.Climates.FindAsync(id);
        if (climate != null)
        {
            try
            {
                _context.Climates.Remove(climate);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "🗑️ Đã xóa khí hậu!";
            }
            catch
            {
                TempData["ErrorMessage"] = "⚠️ Không thể xóa vì khí hậu này đang được sử dụng!";
            }
        }
        return RedirectToPage();
    }
}
