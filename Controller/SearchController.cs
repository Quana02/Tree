using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tree.Models;

namespace Tree.Controllers
{
    [Route("api/search")]
    [ApiController]
    public class SearchController : ControllerBase
    {
        private readonly TreeContext _context;

        public SearchController(TreeContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        [HttpGet("plants")]
        public async Task<IActionResult> SearchPlants([FromQuery] string q)
        {
            if (string.IsNullOrWhiteSpace(q))
            {
                return Ok(new List<object>());
            }

            var results = await _context.Plants
                .Include(p => p.Plantimages)
                .Where(p => p.Commonname.ToLower().Contains(q.ToLower()) ||
                            p.Scientificname.ToLower().Contains(q.ToLower()))
                .Select(p => new
                {
                    id = p.Plantid,
                    name = p.Commonname,
                    scientific = p.Scientificname,
                    image = p.Plantimages.Any() ? p.Plantimages.First().Imageurl : "/images/default-plant.jpg"
                })
                .Take(12)
                .ToListAsync();

            return Ok(results);
        }
    }
}