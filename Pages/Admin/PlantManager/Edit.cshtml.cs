using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Tree.Models;
using System.Text.Json;

namespace Tree.Pages.Admin.PlantManager
{
    public class EditModel : PageModel
    {
        private readonly TreeContext _context;

        public EditModel(TreeContext context) => _context = context;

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

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var plant = await _context.Plants
                .Include(p => p.Plantimages)
                .Include(p => p.Plantclimates)
                .Include(p => p.Plantsoils)
                .Include(p => p.Plantcultivationseasons)
                .Include(p => p.Plantharvestseasons)
                .Include(p => p.Plantpests).ThenInclude(pp => pp.Pest).ThenInclude(p => p.Treatments)
                .Include(p => p.Plantdiseases).ThenInclude(pd => pd.Disease).ThenInclude(d => d.Treatments)
                .Include(p => p.Plantfertilizers)
                .Include(p => p.Plantusages)
                .Include(p => p.Plantgrowths)
                .FirstOrDefaultAsync(p => p.Plantid == id);

            if (plant == null) return NotFound();
            Plant = plant;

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

            SelectedClimateIds = plant.Plantclimates.Select(p => p.Climateid!.Value).ToList();
            SelectedSoilIds = plant.Plantsoils.Select(p => p.Soiltypeid!.Value).ToList();
            SelectedCultivationSeasonIds = plant.Plantcultivationseasons.Select(p => p.Seasonid!.Value).ToList();
            SelectedHarvestSeasonIds = plant.Plantharvestseasons.Select(p => p.Seasonid!.Value).ToList();
            SelectedPestIds = plant.Plantpests.Select(p => p.Pestid!.Value).ToList();
            SelectedDiseaseIds = plant.Plantdiseases.Select(p => p.Diseaseid!.Value).ToList();
            SelectedFertilizerIds = plant.Plantfertilizers.Select(p => p.Fertilizerid!.Value).ToList();
            SelectedUsageIds = plant.Plantusages.Select(p => p.Usageid!.Value).ToList();
            SelectedGrowthIds = plant.Plantgrowths.Select(p => p.Growthcharacteristicid!.Value).ToList();

            SelectedTreatmentsByPestId = plant.Plantpests
                .Where(p => p.Pest != null)
                .ToDictionary(
                    p => p.Pestid!.Value,
                    p => p.Pest!.Treatments.Select(t => t.Treatmentid).ToList()
                );

            SelectedTreatmentsByDiseaseId = plant.Plantdiseases
                .Where(d => d.Disease != null)
                .ToDictionary(
                    d => d.Diseaseid!.Value,
                    d => d.Disease!.Treatments.Select(t => t.Treatmentid).ToList()
                );

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var plantInDb = await _context.Plants
                .Include(p => p.Plantimages)
                .Include(p => p.Plantclimates)
                .Include(p => p.Plantsoils)
                .Include(p => p.Plantcultivationseasons)
                .Include(p => p.Plantharvestseasons)
                .Include(p => p.Plantpests).ThenInclude(pp => pp.Pest).ThenInclude(p => p.Treatments)
                .Include(p => p.Plantdiseases).ThenInclude(pd => pd.Disease).ThenInclude(d => d.Treatments)
                .Include(p => p.Plantfertilizers)
                .Include(p => p.Plantusages)
                .Include(p => p.Plantgrowths)
                .FirstOrDefaultAsync(p => p.Plantid == Plant.Plantid);

            if (plantInDb == null) return NotFound();

            plantInDb.Commonname = Plant.Commonname;
            plantInDb.Scientificname = Plant.Scientificname;
            plantInDb.Description = Plant.Description;
            plantInDb.Categoryid = Plant.Categoryid;
            plantInDb.Updatedat = DateTime.Now;

            void UpdateManyToMany<T>(ICollection<T> collection, List<int> ids, Func<int, T> factory)
            {
                collection.Clear();
                foreach (var id in ids.Distinct())
                    collection.Add(factory(id));
            }

            UpdateManyToMany(plantInDb.Plantclimates, SelectedClimateIds, id => new Plantclimate { Plantid = plantInDb.Plantid, Climateid = id });
            UpdateManyToMany(plantInDb.Plantsoils, SelectedSoilIds, id => new Plantsoil { Plantid = plantInDb.Plantid, Soiltypeid = id });
            UpdateManyToMany(plantInDb.Plantcultivationseasons, SelectedCultivationSeasonIds, id => new Plantcultivationseason { Plantid = plantInDb.Plantid, Seasonid = id });
            UpdateManyToMany(plantInDb.Plantharvestseasons, SelectedHarvestSeasonIds, id => new Plantharvestseason { Plantid = plantInDb.Plantid, Seasonid = id });
            UpdateManyToMany(plantInDb.Plantpests, SelectedPestIds, id => new Plantpest { Plantid = plantInDb.Plantid, Pestid = id });
            UpdateManyToMany(plantInDb.Plantdiseases, SelectedDiseaseIds, id => new Plantdisease { Plantid = plantInDb.Plantid, Diseaseid = id });
            UpdateManyToMany(plantInDb.Plantfertilizers, SelectedFertilizerIds, id => new Plantfertilizer { Plantid = plantInDb.Plantid, Fertilizerid = id });
            UpdateManyToMany(plantInDb.Plantusages, SelectedUsageIds, id => new Plantusage { Plantid = plantInDb.Plantid, Usageid = id });
            UpdateManyToMany(plantInDb.Plantgrowths, SelectedGrowthIds, id => new Plantgrowth { Plantid = plantInDb.Plantid, Growthcharacteristicid = id });

            // Cập nhật thứ tự ảnh
            if (!string.IsNullOrEmpty(ImageIdOrder))
            {
                var stringIds = JsonSerializer.Deserialize<List<string>>(ImageIdOrder) ?? new();
                var orderedIds = stringIds
                    .Select(s => int.TryParse(s, out var id) ? id : (int?)null)
                    .Where(id => id.HasValue)
                    .Select(id => id!.Value)
                    .ToList();

                plantInDb.Plantimages = orderedIds
                    .Select(id => plantInDb.Plantimages.FirstOrDefault(p => p.Imageid == id))
                    .OfType<Plantimage>()
                    .ToList();
            }

            // Xóa ảnh
            foreach (var url in DeletedImageUrls)
            {
                var img = plantInDb.Plantimages.FirstOrDefault(p => p.Imageurl == url);
                if (img != null)
                {
                    _context.Plantimages.Remove(img);
                }
            }

            // Thêm ảnh mới
            foreach (var file in ImageUpload)
            {
                if (file.Length > 0)
                {
                    var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
                    var filePath = Path.Combine("wwwroot/uploads", fileName);
                    using var stream = new FileStream(filePath, FileMode.Create);
                    await file.CopyToAsync(stream);

                    plantInDb.Plantimages.Add(new Plantimage
                    {
                        Plantid = plantInDb.Plantid,
                        Imageurl = $"/uploads/{fileName}"
                    });
                }
            }

            // Gắn lại phương pháp điều trị cho từng sâu hại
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

            // Gắn lại phương pháp điều trị cho từng bệnh hại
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
