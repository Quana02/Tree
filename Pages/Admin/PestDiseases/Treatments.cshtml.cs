using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Tree.Models;

namespace Tree.Pages.Admin;

public class TreatmentsModel : PageModel
{
    private readonly TreeContext _context;
    public TreatmentsModel(TreeContext context) => _context = context;

    public List<Treatment> Treatments { get; set; } = new();

    [BindProperty]
    public Treatment NewTreatment { get; set; } = new();

    public void OnGet()
    {
        Treatments = _context.Treatments.OrderBy(t => t.Description).ToList();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (string.IsNullOrWhiteSpace(NewTreatment.Description))
        {
            TempData["ErrorMessage"] = "⚠️ Vui lòng nhập mô tả giải pháp.";
            return RedirectToPage();
        }

        if (NewTreatment.Treatmentid == 0)
        {
            _context.Treatments.Add(NewTreatment);
            TempData["SuccessMessage"] = "💡 Đã thêm giải pháp!";
        }
        else
        {
            var existing = await _context.Treatments.FindAsync(NewTreatment.Treatmentid);
            if (existing != null)
            {
                existing.Description = NewTreatment.Description;
                TempData["SuccessMessage"] = "✏️ Đã cập nhật giải pháp!";
            }
        }

        await _context.SaveChangesAsync();
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostUpdateAsync(int TreatmentId, string Description)
    {
        var treatment = await _context.Treatments.FindAsync(TreatmentId);
        if (treatment == null) return NotFound();

        treatment.Description = Description;

        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "✏️ Đã cập nhật giải pháp!";
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var treatment = await _context.Treatments.FindAsync(id);
        if (treatment != null)
        {
            _context.Treatments.Remove(treatment);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "🗑️ Đã xóa giải pháp!";
        }
        return RedirectToPage();
    }
}
