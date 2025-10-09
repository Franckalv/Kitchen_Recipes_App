using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Kitchen_Recipes_App.Models;
using Microsoft.AspNetCore.Authorization;

namespace Kitchen_Recipes_App.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RecipesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public RecipesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Recipes
        [HttpGet]
        [Authorize] // Solo usuarios autenticados pueden ver recetas
        public async Task<ActionResult<IEnumerable<Recipe>>> GetRecipes(
            [FromQuery] int page = 1,
            [FromQuery] int size = 10)
        {
            if (page < 1) page = 1;
            if (size < 1 || size > 100) size = 10;

            var data = await _context.Recipes
                .Include(r => r.Ingredients)
                .Include(r => r.PreparationSteps)
                .OrderBy(r => r.recipeName)
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync();

            return Ok(data);
        }

        // GET: api/Recipes/5
        [HttpGet("{id:int}")]
        [Authorize] // Solo usuarios autenticados pueden ver recetas
        public async Task<ActionResult<Recipe>> GetRecipe(int id)
        {
            var recipe = await _context.Recipes
                .Include(r => r.Ingredients)
                .Include(r => r.PreparationSteps)
                .FirstOrDefaultAsync(r => r.id == id);

            return recipe is null ? NotFound() : Ok(recipe);
        }

        // PUT: api/Recipes/5
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")] // Solo administradores pueden modificar
        public async Task<IActionResult> PutRecipe(int id, [FromBody] Recipe body)
        {
            if (id != body.id) return BadRequest("El id de la ruta no coincide con el del cuerpo.");

            // Trae la entidad actual para evitar overposting.
            var entity = await _context.Recipes.FirstOrDefaultAsync(r => r.id == id);
            if (entity is null) return NotFound();

            // Actualiza solo campos permitidos
            entity.recipeName = body.recipeName;
            entity.description = body.description;
            entity.preparationTime = body.preparationTime;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await RecipeExistsAsync(id)) return NotFound();
                throw;
            }

            return NoContent();
        }

        // POST: api/Recipes
        [HttpPost]
        [Authorize(Roles = "Admin")] // Solo administradores pueden crear
        public async Task<ActionResult<Recipe>> PostRecipe([FromBody] Recipe body)
        {
            var entity = new Recipe
            {
                recipeName = body.recipeName,
                description = body.description,
                preparationTime = body.preparationTime
            };

            _context.Recipes.Add(entity);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetRecipe), new { id = entity.id }, entity);
        }

        // DELETE: api/Recipes/5
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")] // Solo administradores pueden eliminar
        public async Task<IActionResult> DeleteRecipe(int id)
        {
            var entity = await _context.Recipes.FindAsync(id);
            if (entity is null) return NotFound();

            _context.Recipes.Remove(entity);
            await _context.SaveChangesAsync(); // Si tus FK son requeridas (recipeId no-null), EF borra hijos en cascada

            return NoContent();
        }

        private Task<bool> RecipeExistsAsync(int id) =>
            _context.Recipes.AnyAsync(e => e.id == id);


    }
}
