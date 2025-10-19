using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Tree.Models;
using System.Globalization;

namespace Tree.Pages.Admin
{
    public class IndexModel : PageModel
    {
        private readonly TreeContext _context;

        public IndexModel(TreeContext context) => _context = context;

        // Tổng quan
        public int TotalPlants { get; set; }
        public int TotalCategories { get; set; }
        public int TotalUsers { get; set; }

        // Biểu đồ
        public List<string> CategoryNames { get; set; } = new();
        public List<int> PlantCountsByCategory { get; set; } = new();

        public List<string> RecentMonthsLabels { get; set; } = new();
        public List<int> RecentMonthsCounts { get; set; } = new();

        public List<string> NewUserMonths { get; set; } = new();
        public List<int> NewUsersPerMonth { get; set; } = new();

        public List<double> AvgRatingsPerCategory { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            // Tổng quan
            TotalPlants = await _context.Plants.CountAsync();
            TotalCategories = await _context.Categories.CountAsync();
            TotalUsers = await _context.Users.CountAsync();

            // Biểu đồ: Cây theo loại
            var categories = await _context.Categories.OrderBy(c => c.Name).ToListAsync();
            CategoryNames = categories.Select(c => c.Name).ToList();
            PlantCountsByCategory = new List<int>();
            foreach (var cat in categories)
            {
                int count = await _context.Plants.CountAsync(p => p.Categoryid == cat.Categoryid);
                PlantCountsByCategory.Add(count);
            }

            // Biểu đồ: Cây thêm 6 tháng gần nhất
            var now = DateTime.Now;
            var last6Months = Enumerable.Range(0, 6).Select(i => now.AddMonths(-i)).OrderBy(d => d).ToList();
            foreach (var month in last6Months)
            {
                var start = new DateTime(month.Year, month.Month, 1);
                var end = start.AddMonths(1);
                int count = await _context.Plants.CountAsync(p => p.Createdat >= start && p.Createdat < end);
                RecentMonthsCounts.Add(count);
                RecentMonthsLabels.Add(month.ToString("MM/yyyy"));
            }

            // Biểu đồ: Người dùng mới theo tháng (6 tháng gần nhất)
            foreach (var month in last6Months)
            {
                var start = new DateTime(month.Year, month.Month, 1);
                var end = start.AddMonths(1);
                int count = await _context.Users.CountAsync(u => u.Createdat >= start && u.Createdat < end);
                NewUsersPerMonth.Add(count);
                NewUserMonths.Add(month.ToString("MM/yyyy"));
            }

            // Biểu đồ: Đánh giá trung bình theo loại cây
            AvgRatingsPerCategory = new List<double>();
            foreach (var cat in categories)
            {
                var ratings = _context.Plants
                    .Where(p => p.Categoryid == cat.Categoryid)
                    .Join(_context.Ratings, p => p.Plantid, r => r.Plantid, (p, r) => r.Ratingvalue)
                    .AsEnumerable();  // chuyển về client

                double avg = ratings.Any() ? ratings.Average() : 0;
                AvgRatingsPerCategory.Add(Math.Round(avg, 2));
            }

            return Page();
        }
    }
}
