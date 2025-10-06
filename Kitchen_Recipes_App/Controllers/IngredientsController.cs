using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Kitchen_Recipes_App.Models;

namespace Kitchen_Recipes_App.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IngredientsController : ControllerBase
    {
        private readonly AppDbContext _context;
        public IngredientsController(AppDbContext context) => _context = context;

        // GET: api/Ingredients?recipeId=1&search=queso&page=1&size=20
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Ingredients>>> GetIngredients(
            [FromQuery] int? recipeId,
            [FromQuery] string? search,
            [FromQuery] int page = 1,
            [FromQuery] int size = 50)
        {
            if (page < 1) page = 1;
            if (size < 1 || size > 200) size = 50;

            var q = _context.Ingredients.AsQueryable();

            if (recipeId.HasValue)
                q = q.Where(i => i.recipeId == recipeId.Value);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                q = q.Where(i => i.ingredientName.ToLower().Contains(term));
            }

            var data = await q
                .OrderBy(i => i.recipeId)
                .ThenBy(i => i.ingredientName)
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync();

            return Ok(data);
        }

        // GET: api/Ingredients/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Ingredients>> GetIngredients(int id)
        {
            var item = await _context.Ingredients.FindAsync(id);
            return item is null ? NotFound() : Ok(item);
        }

        // POST: api/Ingredients
        [HttpPost]
        public async Task<ActionResult<Ingredients>> PostIngredients([FromBody] Ingredients body)
        {
            // 1) Validar receta
            if (!await _context.Recipes.AnyAsync(r => r.id == body.recipeId))
                return BadRequest($"Recipe {body.recipeId} does not exist.");

            // 2) Validar nombre
            var name = body.ingredientName?.Trim();
            if (string.IsNullOrWhiteSpace(name))
                return BadRequest("ingredientName is required.");

            // 3) Evitar duplicado dentro de la misma receta (case-insensitive)
            var dup = await _context.Ingredients.AnyAsync(i =>
                i.recipeId == body.recipeId &&
                i.ingredientName.ToLower() == name.ToLower());
            if (dup)
                return Conflict($"Ingredient '{name}' already exists for recipe {body.recipeId}.");

            var entity = new Ingredients
            {
                ingredientName = name,
                quantity = body.quantity,
                measurementUnit = body.measurementUnit,
                recipeId = body.recipeId
            };

            _context.Ingredients.Add(entity);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetIngredients), new { id = entity.id }, entity);
        }

        // PUT: api/Ingredients/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutIngredients(int id, [FromBody] Ingredients body)
        {
            if (id != body.id)
                return BadRequest("The route id does not match the body id.");

            var entity = await _context.Ingredients.FirstOrDefaultAsync(i => i.id == id);
            if (entity is null) return NotFound();

            // Validar receta destino
            if (!await _context.Recipes.AnyAsync(r => r.id == body.recipeId))
                return BadRequest($"Recipe {body.recipeId} does not exist.");

            var name = body.ingredientName?.Trim();
            if (string.IsNullOrWhiteSpace(name))
                return BadRequest("ingredientName is required.");

            // Duplicado (excluyendo el propio id)
            var dup = await _context.Ingredients.AnyAsync(i =>
                i.id != id &&
                i.recipeId == body.recipeId &&
                i.ingredientName.ToLower() == name.ToLower());
            if (dup)
                return Conflict($"Ingredient '{name}' already exists for recipe {body.recipeId}.");

            // Actualiza solo campos permitidos (evitar overposting)
            entity.ingredientName = name;
            entity.quantity = body.quantity;
            entity.measurementUnit = body.measurementUnit;
            entity.recipeId = body.recipeId;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await IngredientExistsAsync(id)) return NotFound();
                throw;
            }

            return NoContent();
        }

        // DELETE: api/Ingredients/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteIngredients(int id)
        {
            var entity = await _context.Ingredients.FindAsync(id);
            if (entity is null) return NotFound();

            _context.Ingredients.Remove(entity);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private Task<bool> IngredientExistsAsync(int id) =>
            _context.Ingredients.AnyAsync(e => e.id == id);
    }
}
