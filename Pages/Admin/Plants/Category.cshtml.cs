using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Tree.Models;

namespace Tree.Pages.Admin;

public class CategoryModel : PageModel
{
    private readonly TreeContext _context;

    public CategoryModel(TreeContext context)
    {
        _context = context;
    }

    public List<Category> Categories { get; set; } = new();

    [BindProperty]
    public Category NewCategory { get; set; } = new();

    public void OnGet()
    {
        Categories = _context.Categories.OrderBy(c => c.Name).ToList();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        if (NewCategory.Categoryid == 0)
        {
            _context.Categories.Add(NewCategory);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "🎉 Đã thêm loại cây thành công!";
        }
        else
        {
            var existing = await _context.Categories.FindAsync(NewCategory.Categoryid);
            if (existing != null)
            {
                existing.Name = NewCategory.Name;
                existing.Description = NewCategory.Description;
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "✏️ Đã cập nhật loại cây thành công!";
            }
        }

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category != null)
        {
            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "🗑️ Đã xóa loại cây thành công!";
        }
        return RedirectToPage();
    }

    public async Task<IActionResult> OnGetEditAsync(int id)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category != null)
        {
            NewCategory = category;
        }

        Categories = _context.Categories.OrderBy(c => c.Name).ToList();
        return Page();
    }

    public async Task<IActionResult> OnPostUpdateAsync(int Categoryid, string Name, string? Description)
    {
        var category = await _context.Categories.FindAsync(Categoryid);
        if (category != null)
        {
            category.Name = Name;
            category.Description = Description;
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "✏️ Đã sửa loại cây thành công!";
        }
        return RedirectToPage();
    }

}
