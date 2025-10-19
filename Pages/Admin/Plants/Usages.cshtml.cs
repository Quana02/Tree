using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Tree.Models;

namespace Tree.Pages.Admin;

public class UsagesModel : PageModel
{
    private readonly TreeContext _context;
    public UsagesModel(TreeContext context) => _context = context;

    public List<Usage> Usages { get; set; } = new();

    [BindProperty]
    public Usage NewUsage { get; set; } = new();

    public void OnGet()
    {
        Usages = _context.Usages.OrderBy(u => u.Name).ToList();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        if (NewUsage.Usageid == 0)
        {
            _context.Usages.Add(NewUsage);
            TempData["SuccessMessage"] = "✨ Đã thêm công dụng!";
        }
        else
        {
            var existing = await _context.Usages.FindAsync(NewUsage.Usageid);
            if (existing != null)
            {
                existing.Name = NewUsage.Name;
                existing.Description = NewUsage.Description;
                TempData["SuccessMessage"] = "✏️ Đã cập nhật công dụng!";
            }
        }
        await _context.SaveChangesAsync();
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostUpdateAsync(int UsageID, string Name, string? Description)
    {
        var usage = await _context.Usages.FindAsync(UsageID);
        if (usage != null)
        {
            usage.Name = Name;
            usage.Description = Description;
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "✏️ Đã sửa công dụng!";
        }
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var usage = await _context.Usages.FindAsync(id);
        if (usage != null)
        {
            try
            {
                _context.Usages.Remove(usage);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "🗑️ Đã xóa công dụng!";
            }
            catch
            {
                TempData["ErrorMessage"] = "⚠️ Không thể xóa vì công dụng này đang được sử dụng!";
            }
        }
        return RedirectToPage();
    }
}
