using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Tree.Models;
using System.Security.Claims;
using System.Text.Json;

namespace Tree.Pages.Admin.Plants
{
    public class DetailModel : PageModel
    {
        private readonly TreeContext _context;

        public DetailModel(TreeContext context) => _context = context;

        [BindProperty]
        public string? UpdatedContent { get; set; }
        public Plant? Plant { get; set; }
        public List<Climate>? Climates { get; set; }
        public List<Soiltype>? Soils { get; set; }
        public List<Season>? CultivationSeasons { get; set; }
        public List<Season>? HarvestSeasons { get; set; }
        public List<Fertilizer>? Fertilizers { get; set; }
        public List<Usage>? Usages { get; set; }
        public List<Growthcharacteristic>? Growths { get; set; }
        public List<Pest>? Pests { get; set; }
        public List<Disease>? Diseases { get; set; }
        public List<Comment>? Comments { get; set; }
        public double AverageRating { get; set; }
        public int TotalRatings { get; set; }
        public bool HasRated { get; set; }
        public bool IsLoggedIn { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Plant = await _context.Plants
                .Include(p => p.Category)
                .Include(p => p.Plantimages)
                .FirstOrDefaultAsync(p => p.Plantid == id);

            if (Plant == null) return NotFound();

            // Load related data
            Climates = await _context.Plantclimates
                .Where(pc => pc.Plantid == id)
                .Include(pc => pc.Climate)
                .Select(pc => pc.Climate!)
                .ToListAsync() ?? new List<Climate>();

            Soils = await _context.Plantsoils
                .Where(ps => ps.Plantid == id)
                .Include(ps => ps.Soiltype)
                .Select(ps => ps.Soiltype!)
                .ToListAsync() ?? new List<Soiltype>();

            CultivationSeasons = await _context.Plantcultivationseasons
                .Where(pc => pc.Plantid == id)
                .Include(pc => pc.Season)
                .Select(pc => pc.Season!)
                .ToListAsync() ?? new List<Season>();

            HarvestSeasons = await _context.Plantharvestseasons
                .Where(ph => ph.Plantid == id)
                .Include(ph => ph.Season)
                .Select(ph => ph.Season!)
                .ToListAsync() ?? new List<Season>();

            Fertilizers = await _context.Plantfertilizers
                .Where(pf => pf.Plantid == id)
                .Include(pf => pf.Fertilizer)
                .Select(pf => pf.Fertilizer!)
                .ToListAsync() ?? new List<Fertilizer>();

            Usages = await _context.Plantusages
                .Where(pu => pu.Plantid == id)
                .Include(pu => pu.Usage)
                .Select(pu => pu.Usage!)
                .ToListAsync() ?? new List<Usage>();

            Growths = await _context.Plantgrowths
                .Where(pg => pg.Plantid == id)
                .Include(pg => pg.Growthcharacteristic)
                .Select(pg => pg.Growthcharacteristic!)
                .ToListAsync() ?? new List<Growthcharacteristic>();

            Pests = await _context.Plantpests
                .Where(pp => pp.Plantid == id && pp.Pest != null) // lọc null
                .Include(pp => pp.Pest!)
                    .ThenInclude(p => p.Treatments!)             // đánh dấu không null
                .Select(pp => pp.Pest!)
                .ToListAsync() ?? new List<Pest>();

            Diseases = await _context.Plantdiseases
                .Where(pd => pd.Plantid == id && pd.Disease != null) // lọc null
                .Include(pd => pd.Disease!)
                    .ThenInclude(d => d.Treatments!)                 // đánh dấu không null
                .Select(pd => pd.Disease!)
                .ToListAsync() ?? new List<Disease>();

            // ✅ Lấy danh sách rating của cây
            var ratings = await _context.Ratings
                .Where(r => r.Plantid == id)
                .ToListAsync();

            TotalRatings = ratings.Count;
            AverageRating = ratings.Any() ? ratings.Average(r => r.Ratingvalue) : 0;

            // ✅ Lấy comment + user và ánh xạ rating của user tương ứng
            Comments = await _context.Comments
                .Where(c => c.Plantid == id)
                .Include(c => c.User)
                .OrderByDescending(c => c.Createdat)
                .ToListAsync() ?? new List<Comment>();

            foreach (var comment in Comments)
            {
                // Lấy rating của user tương ứng với plant này
                var userRating = ratings.FirstOrDefault(r => r.Userid == comment.Userid)?.Ratingvalue;
                // Lưu tạm vào ViewData để hiển thị sao cạnh tên
                ViewData[$"UserRating_{comment.Userid}"] = userRating;
            }

            // ✅ Kiểm tra đăng nhập và đã đánh giá hay chưa
            IsLoggedIn = User.Identity?.IsAuthenticated ?? false;

            if (IsLoggedIn)
            {
                var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
                HasRated = await _context.Ratings.AnyAsync(r => r.Plantid == id && r.Userid == userId);
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id, int? RatingValue, string Content)
        {
            if (!User.Identity?.IsAuthenticated ?? true)
                return RedirectToPage("/Authentication/Login");

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");

            var plant = await _context.Plants.FindAsync(id);
            if (plant == null) return NotFound();

            // ✅ Lưu đánh giá nếu có
            if (RatingValue.HasValue)
            {
                var existingRating = await _context.Ratings
                    .FirstOrDefaultAsync(r => r.Plantid == id && r.Userid == userId);

                if (existingRating == null)
                {
                    _context.Ratings.Add(new Rating
                    {
                        Userid = userId,
                        Plantid = id,
                        Ratingvalue = RatingValue.Value
                    });
                }
                else
                {
                    existingRating.Ratingvalue = RatingValue.Value;
                    _context.Ratings.Update(existingRating);
                }
            }

            // ✅ Lưu bình luận nếu có
            if (!string.IsNullOrWhiteSpace(Content))
            {
                _context.Comments.Add(new Comment
                {
                    Userid = userId,
                    Plantid = id,
                    Content = Content,
                    Createdat = DateTime.UtcNow
                });
            }

            await _context.SaveChangesAsync();

            return RedirectToPage(new { id });
        }

        public async Task<IActionResult> OnPostEditCommentAsync([FromBody] JsonElement data)
        {
            if (!User.Identity?.IsAuthenticated ?? true)
                return new JsonResult(new { success = false, message = "Not logged in" }) { StatusCode = 401 };

            int id = data.GetProperty("id").GetInt32();
            string content = data.GetProperty("content").GetString() ?? "";

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
            var comment = await _context.Comments.FirstOrDefaultAsync(c => c.Commentid == id && c.Userid == userId);
            if (comment == null)
                return new JsonResult(new { success = false, message = "Not found" }) { StatusCode = 404 };

            comment.Content = content;
            await _context.SaveChangesAsync();

            return new JsonResult(new { success = true });
        }

        public async Task<IActionResult> OnPostDeleteCommentAsync([FromBody] JsonElement data)
        {
            if (!User.Identity?.IsAuthenticated ?? true)
                return new JsonResult(new { success = false, message = "Not logged in" }) { StatusCode = 401 };

            int id = data.GetProperty("id").GetInt32();
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
            var comment = await _context.Comments.FirstOrDefaultAsync(c => c.Commentid == id && c.Userid == userId);
            if (comment == null)
                return new JsonResult(new { success = false, message = "Not found" }) { StatusCode = 404 };

            _context.Comments.Remove(comment);
            await _context.SaveChangesAsync();

            return new JsonResult(new { success = true });
        }
    }
}
