using ShoppingSystem.Models;

namespace ShoppingSystem.Data;

public static class SampleData
{
    public static void Initialize(ShoppingContext db)
    {
        if (db.Products.Any()) return;

        var products = new[]
        {
            new Product { Name = "Banana", Price = 35.5 },
            new Product { Name = "Butter", Price = 82 },
            new Product { Name = "Cola", Price = 40 },
            new Product { Name = "Bread", Price = 25 }
        };
        var customers = new[]
        {
            new Customer { FName = "Shura", LName = "Balaganov", Address = "Kyiv, Khreshchatyk 1", Discount = 5 },
            new Customer { FName = "Ostap", LName = "Bender", Address = "Odesa, Derybasivska 10", Discount = 10 },
            new Customer { FName = "Adam", LName = "Kozlevich", Address = "Lviv, Rynok 5", Discount = 0 }
        };
        var supermarkets = new[]
        {
            new Supermarket { Name = "Billa", Address = "Kyiv, Peremohy 12" },
            new Supermarket { Name = "Silpo", Address = "Lviv, Shevchenka 3" },
            new Supermarket { Name = "ATB", Address = "Odesa, Havanna 7" },
            new Supermarket { Name = "Novus", Address = "Kharkiv, Sumska 20" },
            new Supermarket { Name = "Auchan", Address = "Dnipro, Hagarina 9" }
        };

        db.Products.AddRange(products);
        db.Customers.AddRange(customers);
        db.Supermarkets.AddRange(supermarkets);
        db.SaveChanges();

        var order = new Order
        {
            CustomerId = customers[0].Id,
            SupermarketId = supermarkets[0].Id,
            OrderDate = new DateTime(2020, 8, 23)
        };
        db.Orders.Add(order);
        db.SaveChanges();

        db.OrderDetails.AddRange(
            new OrderDetail { OrderId = order.Id, ProductId = products[0].Id, Quantity = 1 },
            new OrderDetail { OrderId = order.Id, ProductId = products[1].Id, Quantity = 2 },
            new OrderDetail { OrderId = order.Id, ProductId = products[2].Id, Quantity = 1 }
        );
        db.SaveChanges();
    }
}