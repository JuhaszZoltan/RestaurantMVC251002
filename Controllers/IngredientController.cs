using Microsoft.AspNetCore.Mvc;
using RestaurantMVC251002.Data;
using RestaurantMVC251002.Models;

namespace RestaurantMVC251002.Controllers
{
    public class IngredientController : Controller
    {
        private Repository<Ingredient> ingredients;

        public IngredientController(ApplicationDbContext context)
        {
            ingredients = new Repository<Ingredient>(context);
        }

        public async Task<IActionResult> Index()
        {
            return View(await ingredients.GetAllAsync());
        }
    }
}
