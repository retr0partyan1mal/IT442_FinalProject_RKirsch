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

        // POST: api/Batches
        [HttpPost]
        public async Task<IActionResult> CreateBatch(
            [FromBody] Batch batch)
        {
            if (batch == null)
            {
                return BadRequest();
            }

            _context.Batches.Add(batch);

            await _context.SaveChangesAsync();

            // Return the newly created batch
            return CreatedAtAction(
                nameof(GetBatch),
                new { id = batch.BatchId },
                new
                {
                    batch.BatchId,
                    batch.RecipeId,
                    batch.EquipmentId,
                    batch.Volume,
                    batch.ScheduledStartDate,
                    batch.EstimatedFinishDate,
                    batch.Notes
                });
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

        // PUT: api/Batches/1
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateBatch(
            int id,
            [FromBody] UpdateBatchNotesRequest request)
        {
            var batch = await _context.Batches.FindAsync(id);

            if (batch == null)
            {
                return NotFound();
            }

            batch.Notes = request.Notes;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        public class UpdateBatchNotesRequest
        {
            public string Notes { get; set; } = string.Empty;
        }
    }
}
