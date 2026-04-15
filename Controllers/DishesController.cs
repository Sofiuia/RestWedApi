using Microsoft.AspNetCore.Mvc;
using RestaurantSystem.Interfaces;
using RestaurantSystem.Models;

namespace RestaurantSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")] // Шлях буде api/dishes
    public class DishesController : ControllerBase
    {
        private readonly IDishRepository _repository;

        public DishesController(IDishRepository repository)
        {
            _repository = repository;
        }

        [HttpGet] // Метод GET для отримання списку
        public async Task<ActionResult<IEnumerable<Dish>>> GetDishes()
        {
            var dishes = await _repository.GetAllAsync();
            return Ok(dishes);
        }
    }
}