using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Tree.Models;

namespace Tree.Pages.Admin;

public class FertilizersModel : PageModel
{
    private readonly TreeContext _context;
    public FertilizersModel(TreeContext context) => _context = context;

    public List<Fertilizer> Fertilizers { get; set; } = new();

    [BindProperty]
    public Fertilizer NewFertilizer { get; set; } = new();

    public void OnGet()
    {
        Fertilizers = _context.Fertilizers.OrderBy(f => f.Name).ToList();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        if (NewFertilizer.Fertilizerid == 0)
        {
            _context.Fertilizers.Add(NewFertilizer);
            TempData["SuccessMessage"] = "💊 Đã thêm phân bón!";
        }
        else
        {
            var existing = await _context.Fertilizers.FindAsync(NewFertilizer.Fertilizerid);
            if (existing != null)
            {
                existing.Name = NewFertilizer.Name;
                existing.Type = NewFertilizer.Type;
                existing.Description = NewFertilizer.Description;
                TempData["SuccessMessage"] = "✏️ Đã cập nhật phân bón!";
            }
        }
        await _context.SaveChangesAsync();
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostUpdateAsync(int Fertilizerid, string Name, string? Type, string? Description)
    {
        var fert = await _context.Fertilizers.FindAsync(Fertilizerid);
        if (fert != null)
        {
            fert.Name = Name;
            fert.Type = Type;
            fert.Description = Description;
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "✏️ Đã sửa phân bón!";
        }
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var fert = await _context.Fertilizers.FindAsync(id);
        if (fert != null)
        {
            try
            {
                _context.Fertilizers.Remove(fert);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "🗑️ Đã xóa phân bón!";
            }
            catch
            {
                TempData["ErrorMessage"] = "⚠️ Không thể xóa vì phân bón này đang được sử dụng!";
            }
        }
        return RedirectToPage();
    }
}
