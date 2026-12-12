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

        // GET: api/Batches/1
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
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
                    b.ScheduledStartDate,
                    b.EstimatedFinishDate,
                    b.Notes
                })
                .FirstOrDefaultAsync();

            if (batch == null)
                return NotFound();

            return Ok(batch);
        }

        // POST: api/Batches
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateBatchRequest request)
        {
            var batch = new Batch
            {
                RecipeId = request.RecipeId,
                EquipmentId = request.EquipmentId,
                Volume = request.Volume,
                ScheduledStartDate = request.ScheduledStartDate,
                EstimatedFinishDate = request.EstimatedFinishDate,
                Notes = request.Notes
            };

            _context.Batches.Add(batch);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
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

        // PUT: api/Batches/1
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] UpdateBatchRequest request)
        {
            var batch = await _context.Batches.FindAsync(id);

            if (batch == null)
                return NotFound();

            batch.Notes = request.Notes;

            await _context.SaveChangesAsync();

            return NoContent();
        }
    }

    public class CreateBatchRequest
    {
        public int RecipeId { get; set; }
        public int EquipmentId { get; set; }
        public double Volume { get; set; }
        public DateTime ScheduledStartDate { get; set; }
        public DateTime EstimatedFinishDate { get; set; }
        public string Notes { get; set; } = string.Empty;
    }

    public class UpdateBatchRequest
    {
        public string Notes { get; set; } = string.Empty;
    }
}
