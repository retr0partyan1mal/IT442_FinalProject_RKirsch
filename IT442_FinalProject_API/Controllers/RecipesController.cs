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
        public async Task<ActionResult> GetRecipes()
        {
            var recipes = await _context.Recipes
                .AsNoTracking()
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

        // GET: api/Recipes/1
        [HttpGet("{id:int}")]
        public async Task<ActionResult> GetRecipe(int id)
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
            {
                return NotFound();
            }

            return Ok(recipe);
        }

        // GET: api/Recipes/WithEquipment
        [HttpGet("WithEquipment")]
        public async Task<ActionResult> GetRecipesWithEquipment()
        {
            var recipes = await _context.Recipes
                .AsNoTracking()
                .Select(r => new
                {
                    r.RecipeId,
                    r.Name,
                    EquipmentName = r.Equipment != null
                        ? r.Equipment.Name
                        : null
                })
                .ToListAsync();

            return Ok(recipes);
        }
    }
}
