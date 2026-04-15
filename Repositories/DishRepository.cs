using Microsoft.EntityFrameworkCore;
using RestaurantSystem.Models;
using RestaurantSystem.Interfaces;
using RestaurantSystem.Data; // Тут твій AppDbContext

namespace RestaurantSystem.Repositories
{
    public class DishRepository : IDishRepository
    {
        private readonly AppDbContext _context;

        public DishRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Dish>> GetAllAsync()
        {
            return await _context.Dishes.ToListAsync();
        }

        public async Task<Dish?> GetByIdAsync(int id)
        {
            return await _context.Dishes.FindAsync(id);
        }
    }
}