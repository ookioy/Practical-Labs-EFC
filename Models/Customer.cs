using System.ComponentModel.DataAnnotations.Schema;

namespace ShoppingSystem.Models;

public class Customer
{
    public int Id { get; set; }
    public string FName { get; set; }
    public string LName { get; set; }
    public string Address { get; set; }
    public int Discount { get; set; }
    public ICollection<Order> Orders { get; set; }

    [NotMapped]
    public string FullName => $"{FName} {LName}";
}