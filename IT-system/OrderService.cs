using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

public class OrderService
{
    private readonly string filePath = "orders.json";
    private List<Order> orders = new();

    public OrderService()
    {
        Load();
    }

    public void CreateOrder()
    {
        try
        {
            Console.Write("Product: ");
            var product = Console.ReadLine();

            Console.Write("Quantity: ");
            var qty = int.Parse(Console.ReadLine());

            var order = new Order
            {
                Id = orders.Count + 1,
                Product = product,
                Quantity = qty
            };

            orders.Add(order);
            Save();

            Logger.Log("Order created: " + order.Id);
        }
        catch
        {
            Console.WriteLine("Invalid input!");
        }
    }

    public void ListOrders()
    {
        foreach (var o in orders)
        {
            Console.WriteLine($"{o.Id} - {o.Product} - {o.Quantity}");
        }
    }

    private void Save()
    {
        File.WriteAllText(filePath, JsonSerializer.Serialize(orders));
    }

    private void Load()
    {
        if (File.Exists(filePath))
        {
            var json = File.ReadAllText(filePath);
            orders = JsonSerializer.Deserialize<List<Order>>(json) ?? new();
        }
    }
}