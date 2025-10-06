using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Kitchen_Recipes_App.Models;

namespace Kitchen_Recipes_App.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PreparationStepsController : ControllerBase
    {
        private readonly AppDbContext _context;
        public PreparationStepsController(AppDbContext context) => _context = context;

        // GET: api/PreparationSteps?recipeId=1&page=1&size=20
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PreparationSteps>>> GetPreparationSteps(
            [FromQuery] int? recipeId,
            [FromQuery] int page = 1,
            [FromQuery] int size = 50)
        {
            if (page < 1) page = 1;
            if (size < 1 || size > 200) size = 50;

            var q = _context.PreparationSteps.AsQueryable();

            if (recipeId.HasValue)
                q = q.Where(p => p.recipeId == recipeId.Value);

            var data = await q
                .OrderBy(p => p.recipeId)
                .ThenBy(p => p.stepOrder)
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync();

            return Ok(data);
        }

        // GET: api/PreparationSteps/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<PreparationSteps>> GetPreparationSteps(int id)
        {
            var step = await _context.PreparationSteps.FindAsync(id);
            return step is null ? NotFound() : Ok(step);
        }

        // POST: api/PreparationSteps
        [HttpPost]
        public async Task<ActionResult<PreparationSteps>> PostPreparationSteps([FromBody] PreparationSteps body)
        {
            // Validar receta existente
            if (!await _context.Recipes.AnyAsync(r => r.id == body.recipeId))
                return BadRequest($"Recipe {body.recipeId} does not exist.");

            // Validar orden positivo (si aplica)
            if (body.stepOrder <= 0)
                return BadRequest("stepOrder must be a positive number starting at 1.");

            // Validar duplicado de orden dentro de la receta
            var dup = await _context.PreparationSteps
                .AnyAsync(p => p.recipeId == body.recipeId && p.stepOrder == body.stepOrder);
            if (dup)
                return Conflict($"stepOrder {body.stepOrder} already exists for recipe {body.recipeId}.");

            var entity = new PreparationSteps
            {
                stepDescription = body.stepDescription,
                stepOrder = body.stepOrder,
                recipeId = body.recipeId
            };

            _context.PreparationSteps.Add(entity);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetPreparationSteps), new { id = entity.id }, entity);
        }

        // PUT: api/PreparationSteps/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutPreparationSteps(int id, [FromBody] PreparationSteps body)
        {
            if (id != body.id)
                return BadRequest("The route id does not match the body id.");

            var entity = await _context.PreparationSteps.FirstOrDefaultAsync(p => p.id == id);
            if (entity is null) return NotFound();

            // Si cambia de receta o de orden, valida
            if (!await _context.Recipes.AnyAsync(r => r.id == body.recipeId))
                return BadRequest($"Recipe {body.recipeId} does not exist.");

            if (body.stepOrder <= 0)
                return BadRequest("stepOrder must be a positive number starting at 1.");

            var dup = await _context.PreparationSteps.AnyAsync(p =>
                p.recipeId == body.recipeId &&
                p.stepOrder == body.stepOrder &&
                p.id != id);
            if (dup)
                return Conflict($"stepOrder {body.stepOrder} already exists for recipe {body.recipeId}.");

            // Actualiza solo campos permitidos (evitar overposting)
            entity.stepDescription = body.stepDescription;
            entity.stepOrder = body.stepOrder;
            entity.recipeId = body.recipeId;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await StepExistsAsync(id)) return NotFound();
                throw;
            }

            return NoContent();
        }

        // DELETE: api/PreparationSteps/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeletePreparationSteps(int id)
        {
            var entity = await _context.PreparationSteps.FindAsync(id);
            if (entity is null) return NotFound();

            _context.PreparationSteps.Remove(entity);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private Task<bool> StepExistsAsync(int id) =>
            _context.PreparationSteps.AnyAsync(e => e.id == id);
    }
}
