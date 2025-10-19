using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using Tree.Models;

namespace Tree.Pages.Admin.PlantManager
{
    public class CreateModel : PageModel
    {
        private readonly TreeContext _context;

        public CreateModel(TreeContext context) => _context = context;

        [BindProperty] public Plant Plant { get; set; } = new();
        [BindProperty] public List<IFormFile> ImageUpload { get; set; } = new();
        [BindProperty] public List<string> DeletedImageUrls { get; set; } = new();
        [BindProperty] public string ImageIdOrder { get; set; } = "";

        public List<Category> Categories { get; set; } = new();
        public List<Climate> Climates { get; set; } = new();
        public List<Soiltype> Soils { get; set; } = new();
        public List<Season> Seasons { get; set; } = new();
        public List<Pest> Pests { get; set; } = new();
        public List<Disease> Diseases { get; set; } = new();
        public List<Fertilizer> Fertilizers { get; set; } = new();
        public List<Usage> Usages { get; set; } = new();
        public List<Growthcharacteristic> Growths { get; set; } = new();
        public List<Treatment> Treatments { get; set; } = new();

        [BindProperty] public List<int> SelectedClimateIds { get; set; } = new();
        [BindProperty] public List<int> SelectedSoilIds { get; set; } = new();
        [BindProperty] public List<int> SelectedCultivationSeasonIds { get; set; } = new();
        [BindProperty] public List<int> SelectedHarvestSeasonIds { get; set; } = new();
        [BindProperty] public List<int> SelectedPestIds { get; set; } = new();
        [BindProperty] public List<int> SelectedDiseaseIds { get; set; } = new();
        [BindProperty] public List<int> SelectedFertilizerIds { get; set; } = new();
        [BindProperty] public List<int> SelectedUsageIds { get; set; } = new();
        [BindProperty] public List<int> SelectedGrowthIds { get; set; } = new();

        [BindProperty] public Dictionary<int, List<int>> SelectedTreatmentsByPestId { get; set; } = new();
        [BindProperty] public Dictionary<int, List<int>> SelectedTreatmentsByDiseaseId { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            Categories = await _context.Categories.ToListAsync();
            Climates = await _context.Climates.ToListAsync();
            Soils = await _context.Soiltypes.ToListAsync();
            Seasons = await _context.Seasons.ToListAsync();
            Pests = await _context.Pests.ToListAsync();
            Diseases = await _context.Diseases.ToListAsync();
            Fertilizers = await _context.Fertilizers.ToListAsync();
            Usages = await _context.Usages.ToListAsync();
            Growths = await _context.Growthcharacteristics.ToListAsync();
            Treatments = await _context.Treatments.ToListAsync();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            Plant.Createdat = DateTime.Now;
            Plant.Updatedat = DateTime.Now;

            _context.Plants.Add(Plant);
            await _context.SaveChangesAsync();

            void AddManyToMany<T>(List<int> ids, Func<int, T> factory) where T : class
            {
                foreach (var id in ids.Distinct())
                    _context.Add(factory(id));
            }

            AddManyToMany(SelectedClimateIds, id => new Plantclimate { Plantid = Plant.Plantid, Climateid = id });
            AddManyToMany(SelectedSoilIds, id => new Plantsoil { Plantid = Plant.Plantid, Soiltypeid = id });
            AddManyToMany(SelectedCultivationSeasonIds, id => new Plantcultivationseason { Plantid = Plant.Plantid, Seasonid = id });
            AddManyToMany(SelectedHarvestSeasonIds, id => new Plantharvestseason { Plantid = Plant.Plantid, Seasonid = id });
            AddManyToMany(SelectedPestIds, id => new Plantpest { Plantid = Plant.Plantid, Pestid = id });
            AddManyToMany(SelectedDiseaseIds, id => new Plantdisease { Plantid = Plant.Plantid, Diseaseid = id });
            AddManyToMany(SelectedFertilizerIds, id => new Plantfertilizer { Plantid = Plant.Plantid, Fertilizerid = id });
            AddManyToMany(SelectedUsageIds, id => new Plantusage { Plantid = Plant.Plantid, Usageid = id });
            AddManyToMany(SelectedGrowthIds, id => new Plantgrowth { Plantid = Plant.Plantid, Growthcharacteristicid = id });

            // Thêm ảnh mới
            foreach (var file in ImageUpload)
            {
                if (file.Length > 0)
                {
                    var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
                    var filePath = Path.Combine("wwwroot/uploads", fileName);
                    using var stream = new FileStream(filePath, FileMode.Create);
                    await file.CopyToAsync(stream);

                    _context.Plantimages.Add(new Plantimage
                    {
                        Plantid = Plant.Plantid,
                        Imageurl = $"/uploads/{fileName}"
                    });
                }
            }

            // Gắn phương pháp điều trị cho từng sâu hại
            foreach (var kvp in SelectedTreatmentsByPestId)
            {
                var pest = await _context.Pests
                    .Include(p => p.Treatments)
                    .FirstOrDefaultAsync(p => p.Pestid == kvp.Key);

                if (pest != null)
                {
                    pest.Treatments.Clear();
                    var treatments = await _context.Treatments
                        .Where(t => kvp.Value.Contains(t.Treatmentid))
                        .ToListAsync();

                    foreach (var t in treatments)
                        pest.Treatments.Add(t);
                }
            }

            // Gắn phương pháp điều trị cho từng bệnh hại
            foreach (var kvp in SelectedTreatmentsByDiseaseId)
            {
                var disease = await _context.Diseases
                    .Include(d => d.Treatments)
                    .FirstOrDefaultAsync(d => d.Diseaseid == kvp.Key);

                if (disease != null)
                {
                    disease.Treatments.Clear();
                    var treatments = await _context.Treatments
                        .Where(t => kvp.Value.Contains(t.Treatmentid))
                        .ToListAsync();

                    foreach (var t in treatments)
                        disease.Treatments.Add(t);
                }
            }

            await _context.SaveChangesAsync();
            return RedirectToPage("/Admin/PlantManager");
        }
    }
}
