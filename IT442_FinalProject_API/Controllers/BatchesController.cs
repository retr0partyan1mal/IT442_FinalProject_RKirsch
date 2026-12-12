using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using IT442_FinalProject_ClassLibrary.Models;

namespace IT442_FinalProject_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BatchesController : ControllerBase
    {
        private readonly MMABooksContext _context;

        public BatchesController(MMABooksContext context)
        {
            _context = context;
        }

        // GET: api/Batches
        [HttpGet]
        public async Task<IActionResult> GetBatches()
        {
            var batches = await _context.Batches
                .AsNoTracking()
                .Select(b => new
                {
                    b.BatchId,
                    b.RecipeId,
                    b.EquipmentId,
                    b.Volume,
                    b.ScheduledStartDate,
                    b.EstimatedFinishDate,
                    b.Notes
                })
                .ToListAsync();

            return Ok(batches);
        }

        // GET: api/Batches/1
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetBatch(int id)
        {
            var batch = await _context.Batches
                .AsNoTracking()
                .Where(b => b.BatchId == id)
                .Select(b => new
                {
                    b.BatchId,
                    b.RecipeId,
                    b.EquipmentId,
                    b.Volume,
                    b.Notes
                })
                .FirstOrDefaultAsync();

            if (batch == null)
            {
                return NotFound();
            }

            return Ok(batch);
        }

        // GET: api/Batches/WithRecipes
        [HttpGet("WithRecipes")]
        public async Task<IActionResult> GetBatchesWithRecipes()
        {
            var batches = await _context.Batches
                .AsNoTracking()
                .Select(b => new
                {
                    b.BatchId,
                    b.Volume,
                    b.Notes,
                    RecipeName = b.Recipe != null
                        ? b.Recipe.Name
                        : null
                })
                .ToListAsync();

            return Ok(batches);
        }
    }
}
