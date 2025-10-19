using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Tree.Models;

namespace Tree.Pages.Admin;

public class GrowthModel : PageModel
{
    private readonly TreeContext _context;
    public GrowthModel(TreeContext context) => _context = context;

    public List<Growthcharacteristic> Growths { get; set; } = new();

    [BindProperty]
    public Growthcharacteristic NewGrowth { get; set; } = new();

    public void OnGet()
    {
        Growths = _context.Growthcharacteristics.OrderBy(g => g.Name).ToList();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        if (NewGrowth.Growthcharacteristicid == 0)
        {
            _context.Growthcharacteristics.Add(NewGrowth);
            TempData["SuccessMessage"] = "🌱 Đã thêm đặc tính sinh trưởng!";
        }
        else
        {
            var existing = await _context.Growthcharacteristics.FindAsync(NewGrowth.Growthcharacteristicid);
            if (existing != null)
            {
                existing.Name = NewGrowth.Name;
                existing.Description = NewGrowth.Description;
                TempData["SuccessMessage"] = "✏️ Đã cập nhật đặc tính sinh trưởng!";
            }
        }
        await _context.SaveChangesAsync();
        return RedirectToPage();
    }

    // Cập nhật từ form inline
    public async Task<IActionResult> OnPostUpdateAsync(int Growthcharacteristicid, string Name, string? Description)
    {
        var growth = await _context.Growthcharacteristics.FindAsync(Growthcharacteristicid);
        if (growth != null)
        {
            growth.Name = Name;
            growth.Description = Description;
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "✏️ Đã sửa đặc tính sinh trưởng!";
        }
        return RedirectToPage();
    }

    // Xóa
    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var growth = await _context.Growthcharacteristics.FindAsync(id);
        if (growth != null)
        {
            try
            {
                _context.Growthcharacteristics.Remove(growth);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "🗑️ Đã xóa đặc tính sinh trưởng!";
            }
            catch
            {
                TempData["ErrorMessage"] = "⚠️ Không thể xóa vì đặc tính này đang được sử dụng!";
            }
        }
        return RedirectToPage();
    }
}