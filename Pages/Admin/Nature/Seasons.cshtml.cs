using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Tree.Models;

namespace Tree.Pages.Admin;

public class SeasonsModel : PageModel
{
    private readonly TreeContext _context;
    public SeasonsModel(TreeContext context) => _context = context;

    public List<Season> Seasons { get; set; } = new();

    [BindProperty]
    public Season NewSeason { get; set; } = new();

    public void OnGet()
    {
        Seasons = _context.Seasons.OrderBy(s => s.Name).ToList();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        if (NewSeason.Seasonid == 0)
        {
            _context.Seasons.Add(NewSeason);
            TempData["SuccessMessage"] = "🌱 Đã thêm mùa vụ!";
        }
        else
        {
            var existing = await _context.Seasons.FindAsync(NewSeason.Seasonid);
            if (existing != null)
            {
                existing.Name = NewSeason.Name;
                existing.Description = NewSeason.Description;
                TempData["SuccessMessage"] = "✏️ Đã cập nhật mùa vụ!";
            }
        }
        await _context.SaveChangesAsync();
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostUpdateAsync(int SeasonID, string Name, string? Description)
    {
        var season = await _context.Seasons.FindAsync(SeasonID);
        if (season != null)
        {
            season.Name = Name;
            season.Description = Description;
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "✏️ Đã sửa mùa vụ!";
        }
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var season = await _context.Seasons.FindAsync(id);
        if (season != null)
        {
            try
            {
                _context.Seasons.Remove(season);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "🗑️ Đã xóa mùa vụ!";
            }
            catch
            {
                TempData["ErrorMessage"] = "⚠️ Không thể xóa vì mùa vụ này đang được sử dụng!";
            }
        }
        return RedirectToPage();
    }
}
