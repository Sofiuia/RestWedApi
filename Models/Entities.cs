using System.ComponentModel.DataAnnotations;

namespace RestaurantSystem.Models
{
    public class RestaurantTable {
        public int Id { get; set; }
        public int Number { get; set; }
        public virtual TableDetail? Detail { get; set; } // Додали ?
    }

    public class TableDetail {
        [Key]
        public int Id { get; set; }
        public string? Info { get; set; } // Додали ?
        public int RestaurantTableId { get; set; }
        public virtual RestaurantTable? Table { get; set; } // Додали ?
    }

    public class Waiter {
        public int Id { get; set; }
        public string? Name { get; set; } // Додали ?
        public virtual ICollection<Order>? Orders { get; set; } // Додали ?
    }

    public class Order {
        public int Id { get; set; }
        public DateTime OrderDateTime { get; set; }
        public int WaiterId { get; set; }
        public virtual Waiter? Waiter { get; set; } // Додали ?
        public virtual ICollection<Dish>? Dishes { get; set; } // Додали ?
    }

    public class Dish {
        public int Id { get; set; }
        public string? Name { get; set; } // Додали ?
        public decimal Price { get; set; }
        public virtual ICollection<Order>? Orders { get; set; } // Додали ?
    }
}