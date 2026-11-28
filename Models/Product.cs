using System.ComponentModel.DataAnnotations.Schema;

namespace ShoppingSystem.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public double Price { get; set; }
    public ICollection<OrderDetail> OrderDetails { get; set; }

    [NotMapped]
    public string NameWithPrice => $"{Name} - {Price:0.00}";
}