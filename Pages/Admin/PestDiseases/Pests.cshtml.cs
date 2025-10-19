using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Tree.Models;

namespace Tree.Pages.Admin;

public class PestsModel : PageModel
{
    private readonly TreeContext _context;
    public PestsModel(TreeContext context) => _context = context;

    public List<Pest> Pests { get; set; } = new();

    [BindProperty]
    public Pest NewPest { get; set; } = new();

    public void OnGet()
    {
        Pests = _context.Pests.OrderBy(p => p.Name).ToList();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        if (NewPest.Pestid == 0)
        {
            _context.Pests.Add(NewPest);
            TempData["SuccessMessage"] = "🐛 Đã thêm sâu hại!";
        }
        else
        {
            var existing = await _context.Pests.FindAsync(NewPest.Pestid);
            if (existing != null)
            {
                existing.Name = NewPest.Name;
                existing.Description = NewPest.Description;
                TempData["SuccessMessage"] = "✏️ Đã cập nhật sâu hại!";
            }
        }
        await _context.SaveChangesAsync();
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostUpdateAsync(int PestID, string Name, string? Description)
    {
        var pest = await _context.Pests.FindAsync(PestID);
        if (pest != null)
        {
            pest.Name = Name;
            pest.Description = Description;
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "✏️ Đã sửa sâu hại!";
        }
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var pest = await _context.Pests.FindAsync(id);
        if (pest != null)
        {
            try
            {
                _context.Pests.Remove(pest);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "🗑️ Đã xóa sâu hại!";
            }
            catch
            {
                TempData["ErrorMessage"] = "⚠️ Không thể xóa vì sâu hại này đang được sử dụng!";
            }
        }
        return RedirectToPage();
    }
}
