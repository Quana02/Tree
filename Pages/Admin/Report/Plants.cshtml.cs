using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Tree.Models;

namespace Tree.Pages.Admin.Report;

public class PlantsModel : PageModel
{
    private readonly TreeContext _context;
    public PlantsModel(TreeContext context) => _context = context;

    public List<PlantReportItem> ReportItems { get; set; } = new();

    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }

    public async Task OnGetAsync(DateTime? FromDate, DateTime? ToDate)
    {
        this.FromDate = FromDate;
        this.ToDate = ToDate;

        var query = _context.Plants
            .Include(p => p.Plantpests)
            .Include(p => p.Plantdiseases)
            .Include(p => p.Plantfertilizers)
            .Include(p => p.Plantcultivationseasons)
            .Include(p => p.Plantharvestseasons)
            .AsQueryable();

        if (FromDate.HasValue)
            query = query.Where(p => p.Createdat >= FromDate.Value);

        if (ToDate.HasValue)
            query = query.Where(p => p.Createdat <= ToDate.Value);

        ReportItems = await query
            .Select(p => new PlantReportItem
            {
                PlantName = p.Commonname,
                ScientificName = p.Scientificname,
                PestCount = p.Plantpests.Count,
                DiseaseCount = p.Plantdiseases.Count,
                FertilizerCount = p.Plantfertilizers.Count,
                CultivationSeasons = p.Plantcultivationseasons.Count,
                HarvestSeasons = p.Plantharvestseasons.Count
            }).ToListAsync();
    }

    public class PlantReportItem
    {
        public string PlantName { get; set; } = "";
        public string ScientificName { get; set; } = "";
        public int PestCount { get; set; }
        public int DiseaseCount { get; set; }
        public int FertilizerCount { get; set; }
        public int CultivationSeasons { get; set; }
        public int HarvestSeasons { get; set; }
    }
}
