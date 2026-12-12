using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using IT442_FinalProject_ClassLibrary.Models;

namespace IT442_FinalProject_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RecipeIngredientsController : ControllerBase
    {
        private readonly MMABooksContext _context;

        public RecipeIngredientsController(MMABooksContext context)
        {
            _context = context;
        }

        // GET: api/RecipeIngredients
        [HttpGet]
        public async Task<IActionResult> GetRecipeIngredients()
        {
            var ingredients = await _context.RecipeIngredients
                .AsNoTracking()
                .Select(r => new
                {
                    r.RecipeIngredientId,
                    r.RecipeId,
                    r.IngredientId,
                    r.Quantity,
                    r.Time,
                    r.UseDuringId
                })
                .ToListAsync();

            return Ok(ingredients);
        }

        // GET: api/RecipeIngredients/3
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetRecipeIngredient(int id)
        {
            var ingredient = await _context.RecipeIngredients
                .AsNoTracking()
                .Where(r => r.RecipeIngredientId == id)
                .Select(r => new
                {
                    r.RecipeIngredientId,
                    r.RecipeId,
                    r.IngredientId,
                    r.Quantity
                })
                .FirstOrDefaultAsync();

            if (ingredient == null)
            {
                return NotFound();
            }

            return Ok(ingredient);
        }

        // GET: api/RecipeIngredients/ByRecipe/1
        [HttpGet("ByRecipe/{recipeId:int}")]
        public async Task<IActionResult> GetByRecipe(int recipeId)
        {
            var ingredients = await _context.RecipeIngredients
                .AsNoTracking()
                .Where(r => r.RecipeId == recipeId)
                .Select(r => new
                {
                    r.RecipeIngredientId,
                    r.RecipeId,
                    r.IngredientId,
                    r.Quantity
                })
                .ToListAsync();

            return Ok(ingredients);
        }
    }
}
