using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Tree.Models;

namespace Tree.Pages.Admin;

public class DiseasesModel : PageModel
{
    private readonly TreeContext _context;
    public DiseasesModel(TreeContext context) => _context = context;

    public List<Disease> Diseases { get; set; } = new();

    [BindProperty]
    public Disease NewDisease { get; set; } = new();

    public void OnGet()
    {
        Diseases = _context.Diseases.OrderBy(d => d.Name).ToList();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (string.IsNullOrWhiteSpace(NewDisease.Name))
        {
            TempData["ErrorMessage"] = "⚠️ Vui lòng nhập tên bệnh hại.";
            return RedirectToPage();
        }

        if (NewDisease.Diseaseid == 0)
        {
            _context.Diseases.Add(NewDisease);
            TempData["SuccessMessage"] = "🦠 Đã thêm bệnh hại!";
        }
        else
        {
            var existing = await _context.Diseases.FindAsync(NewDisease.Diseaseid);
            if (existing != null)
            {
                existing.Name = NewDisease.Name;
                existing.Description = NewDisease.Description;
                TempData["SuccessMessage"] = "✏️ Đã cập nhật bệnh hại!";
            }
        }

        await _context.SaveChangesAsync();
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostUpdateAsync(int DiseaseId, string Name, string? Description)
    {
        var disease = await _context.Diseases.FindAsync(DiseaseId);
        if (disease == null) return NotFound();

        disease.Name = Name;
        disease.Description = Description;

        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "✏️ Đã cập nhật bệnh hại!";
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var disease = await _context.Diseases.FindAsync(id);
        if (disease != null)
        {
            _context.Diseases.Remove(disease);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "🗑️ Đã xóa bệnh hại!";
        }
        return RedirectToPage();
    }
}
