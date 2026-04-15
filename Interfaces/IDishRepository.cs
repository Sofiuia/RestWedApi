using RestaurantSystem.Models; // Перевір, щоб назва збігалася з твоєю папкою моделей

namespace RestaurantSystem.Interfaces
{
    public interface IDishRepository
    {
        Task<IEnumerable<Dish>> GetAllAsync();
        Task<Dish?> GetByIdAsync(int id);
    }
}