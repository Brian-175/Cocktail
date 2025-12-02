using Cocktail.Data;
using Cocktail.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Cocktail.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DrinksController : ControllerBase
    {
        private readonly CocktailContext _context;

        public DrinksController(CocktailContext context)
        {
            _context = context;
        }

        // GET: api/drinks
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Drink>>> GetDrinks()
        {
            return await _context.Drinks
                .Include(d => d.DrinkIngredients)
                    .ThenInclude(di => di.Ingredient)
                .ToListAsync();
        }

        // GET: api/drinks/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Drink>> GetDrink(int id)
        {
            var drink = await _context.Drinks
                .Include(d => d.DrinkIngredients)
                    .ThenInclude(di => di.Ingredient)
                .FirstOrDefaultAsync(d => d.DrinkId == id);

            if (drink == null)
            {
                return NotFound();
            }

            return drink;
        }

        // POST: api/drinks
        [HttpPost]
        public async Task<ActionResult<Drink>> PostDrink(Drink drink)
        {
            if (drink.DrinkIngredients != null)
            {
                foreach (var di in drink.DrinkIngredients)
                {
                    if (!_context.Ingredients.Any(i => i.IngredientId == di.IngredientId))
                        return BadRequest($"IngredientId {di.IngredientId} does not exist.");
                }
            }

            _context.Drinks.Add(drink);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetDrink), new { id = drink.DrinkId }, drink);
        }

        // PUT: api/drinks/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutDrink(int id, Drink drink)
        {
            if (id != drink.DrinkId)
                return BadRequest();

            _context.Entry(drink).State = EntityState.Modified;

            // Replace old DrinkIngredients with new ones
            var oldIngredients = _context.DrinkIngredients.Where(di => di.DrinkId == id);
            _context.DrinkIngredients.RemoveRange(oldIngredients);

            if (drink.DrinkIngredients != null)
                _context.DrinkIngredients.AddRange(drink.DrinkIngredients);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Drinks.Any(d => d.DrinkId == id))
                    return NotFound();
                else
                    throw;
            }

            return NoContent();
        }

        // DELETE: api/drinks/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDrink(int id)
        {
            var drink = await _context.Drinks.FindAsync(id);
            if (drink == null)
            {
                return NotFound();
            }

            _context.Drinks.Remove(drink);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
