using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Tree.Models;

namespace Tree.Pages.Admin
{
    public class PlantManagerModel : PageModel
    {
        private readonly TreeContext _context;
        private const int PageSize = 10;

        public PlantManagerModel(TreeContext context) => _context = context;

        public List<Plant> Plants { get; set; } = new();
        public List<Category> Categories { get; set; } = new();
        public List<Climate> Climates { get; set; } = new();
        public List<Soiltype> Soiltypes { get; set; } = new();
        public List<Season> Seasons { get; set; } = new();
        public List<Growthcharacteristic> Growths { get; set; } = new();
        public List<Pest> Pests { get; set; } = new();
        public List<Fertilizer> Fertilizers { get; set; } = new();
        public List<Usage> Usages { get; set; } = new();

        [BindProperty(SupportsGet = true)] public string? Q { get; set; }
        [BindProperty(SupportsGet = true)] public int CurrentPageNumber { get; set; } = 1;
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }

        [BindProperty(SupportsGet = true)] public List<int> CategoryIds { get; set; } = new();
        [BindProperty(SupportsGet = true)] public List<int> ClimateIds { get; set; } = new();
        [BindProperty(SupportsGet = true)] public List<int> SoilTypeIds { get; set; } = new();
        [BindProperty(SupportsGet = true)] public List<int> SeasonCultivateIds { get; set; } = new();
        [BindProperty(SupportsGet = true)] public List<int> SeasonHarvestIds { get; set; } = new();
        [BindProperty(SupportsGet = true)] public List<int> GrowthCharacteristicIds { get; set; } = new();
        [BindProperty(SupportsGet = true)] public List<int> PestIds { get; set; } = new();
        [BindProperty(SupportsGet = true)] public List<int> FertilizerIds { get; set; } = new();
        [BindProperty(SupportsGet = true)] public List<int> UsageIds { get; set; } = new();

        public async Task OnGetAsync()
        {
            Categories = await _context.Categories.ToListAsync();
            Climates = await _context.Climates.ToListAsync();
            Soiltypes = await _context.Soiltypes.ToListAsync();
            Seasons = await _context.Seasons.ToListAsync();
            Growths = await _context.Growthcharacteristics.ToListAsync();
            Pests = await _context.Pests.ToListAsync();
            Fertilizers = await _context.Fertilizers.ToListAsync();
            Usages = await _context.Usages.ToListAsync();

            var query = _context.Plants
                .Include(p => p.Category)
                .Include(p => p.Plantimages)
                .Include(p => p.Plantclimates)
                .Include(p => p.Plantsoils)
                .Include(p => p.Plantcultivationseasons)
                .Include(p => p.Plantharvestseasons)
                .Include(p => p.Plantgrowths)
                .Include(p => p.Plantpests)
                .Include(p => p.Plantfertilizers)
                .Include(p => p.Plantusages)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(Q))
            {
                var keyword = Q.ToLower();
                query = query.Where(p =>
                    p.Commonname.ToLower().Contains(keyword) ||
                    p.Scientificname.ToLower().Contains(keyword));
            }

            if (CategoryIds.Any())
                query = query.Where(p => p.Categoryid.HasValue && CategoryIds.Contains(p.Categoryid.Value));

            if (ClimateIds.Any())
                query = query.Where(p => p.Plantclimates.Any(c => c.Climateid.HasValue && ClimateIds.Contains(c.Climateid.Value)));

            if (SoilTypeIds.Any())
                query = query.Where(p => p.Plantsoils.Any(s => s.Soiltypeid.HasValue && SoilTypeIds.Contains(s.Soiltypeid.Value)));

            if (SeasonCultivateIds.Any())
                query = query.Where(p => p.Plantcultivationseasons.Any(s => s.Seasonid.HasValue && SeasonCultivateIds.Contains(s.Seasonid.Value)));

            if (SeasonHarvestIds.Any())
                query = query.Where(p => p.Plantharvestseasons.Any(s => s.Seasonid.HasValue && SeasonHarvestIds.Contains(s.Seasonid.Value)));

            if (GrowthCharacteristicIds.Any())
                query = query.Where(p => p.Plantgrowths.Any(g => g.Growthcharacteristicid.HasValue && GrowthCharacteristicIds.Contains(g.Growthcharacteristicid.Value)));

            if (PestIds.Any())
                query = query.Where(p => p.Plantpests.Any(pest => pest.Pestid.HasValue && PestIds.Contains(pest.Pestid.Value)));

            if (FertilizerIds.Any())
                query = query.Where(p => p.Plantfertilizers.Any(f => f.Fertilizerid.HasValue && FertilizerIds.Contains(f.Fertilizerid.Value)));

            if (UsageIds.Any())
                query = query.Where(p => p.Plantusages.Any(u => u.Usageid.HasValue && UsageIds.Contains(u.Usageid.Value)));

            var totalCount = await query.CountAsync();
            TotalPages = (int)Math.Ceiling(totalCount / (double)PageSize);
            CurrentPage = CurrentPageNumber;

            Plants = await query
                .OrderByDescending(p => p.Createdat)
                .Skip((CurrentPageNumber - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();
        }
    }
}
