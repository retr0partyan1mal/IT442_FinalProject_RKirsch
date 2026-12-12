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

        public RecipeIngredientsController(
            MMABooksContext context)
        {
            _context = context;
        }

        // GET: api/RecipeIngredients
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var ingredients = await _context.RecipeIngredients
                .AsNoTracking()
                .OrderBy(r => r.RecipeIngredientId)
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
        public async Task<IActionResult> GetById(int id)
        {
            var ingredient = await _context.RecipeIngredients
                .AsNoTracking()
                .Where(r => r.RecipeIngredientId == id)
                .Select(r => new
                {
                    r.RecipeIngredientId,
                    r.RecipeId,
                    r.IngredientId,
                    r.Quantity,
                    r.Time,
                    r.UseDuringId
                })
                .FirstOrDefaultAsync();

            if (ingredient == null)
                return NotFound();

            return Ok(ingredient);
        }

        // GET: api/RecipeIngredients/ByRecipe/1
        [HttpGet("ByRecipe/{recipeId:int}")]
        public async Task<IActionResult> GetByRecipe(int recipeId)
        {
            var ingredients = await _context.RecipeIngredients
                .AsNoTracking()
                .Where(r => r.RecipeId == recipeId)
                .OrderBy(r => r.RecipeIngredientId)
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

        // POST: api/RecipeIngredients
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateRecipeIngredientRequest request)
        {
            var ingredient = new RecipeIngredient
            {
                RecipeId = request.RecipeId,
                IngredientId = request.IngredientId,
                Quantity = request.Quantity,
                Time = request.Time,
                UseDuringId = request.UseDuringId
            };

            _context.RecipeIngredients.Add(ingredient);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = ingredient.RecipeIngredientId },
                new
                {
                    ingredient.RecipeIngredientId,
                    ingredient.RecipeId,
                    ingredient.IngredientId,
                    ingredient.Quantity,
                    ingredient.Time,
                    ingredient.UseDuringId
                });
        }
    }

    public class CreateRecipeIngredientRequest
    {
        public int RecipeId { get; set; }
        public int IngredientId { get; set; }
        public double Quantity { get; set; }
        public int Time { get; set; }
        public int UseDuringId { get; set; }
    }
}
