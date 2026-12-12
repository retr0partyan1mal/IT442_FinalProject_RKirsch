using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using IT442_FinalProject_ClassLibrary.Models;

namespace IT442_FinalProject_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RecipesController : ControllerBase
    {
        private readonly MMABooksContext _context;

        public RecipesController(MMABooksContext context)
        {
            _context = context;
        }

        // GET: api/Recipes
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var recipes = await _context.Recipes
                .AsNoTracking()
                .OrderBy(r => r.Name)
                .Select(r => new
                {
                    r.RecipeId,
                    r.Name,
                    r.Brewer,
                    r.Volume,
                    r.EquipmentId,
                    r.StyleId
                })
                .ToListAsync();

            return Ok(recipes);
        }

        // GET: api/Recipes/2
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var recipe = await _context.Recipes
                .AsNoTracking()
                .Where(r => r.RecipeId == id)
                .Select(r => new
                {
                    r.RecipeId,
                    r.Name,
                    r.Brewer,
                    r.Volume,
                    r.EquipmentId,
                    r.StyleId
                })
                .FirstOrDefaultAsync();

            if (recipe == null)
                return NotFound();

            return Ok(recipe);
        }

        // POST: api/Recipes
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateRecipeRequest request)
        {
            var recipe = new Recipe
            {
                Name = request.Name,
                Volume = request.Volume,
                Brewer = request.Brewer,
                EquipmentId = request.EquipmentId,
                StyleId = request.StyleId
            };

            _context.Recipes.Add(recipe);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = recipe.RecipeId },
                new
                {
                    recipe.RecipeId,
                    recipe.Name,
                    recipe.Volume,
                    recipe.Brewer,
                    recipe.EquipmentId,
                    recipe.StyleId
                });
        }
    }

    public class CreateRecipeRequest
    {
        public string Name { get; set; } = string.Empty;
        public double Volume { get; set; }
        public string Brewer { get; set; } = string.Empty;
        public int EquipmentId { get; set; }
        public int StyleId { get; set; }
    }
}
