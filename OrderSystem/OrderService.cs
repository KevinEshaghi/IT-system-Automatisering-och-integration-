using System;
using System.Collections.Generic;
using System.IO;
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
        Console.Write("Product: ");
        var product = Console.ReadLine();

        // Validering (stoppar tom input)
        if (string.IsNullOrWhiteSpace(product))
        {
            Console.WriteLine("Invalid product!");
            return;
        }

        Console.Write("Quantity: ");
        if (!int.TryParse(Console.ReadLine(), out int qty))
        {
            Console.WriteLine("Invalid quantity!");
            return;
        }

        var order = new Order
        {
            Id = orders.Count + 1,
            Product = product,
            Quantity = qty
        };

        orders.Add(order);
        Save();

        Console.WriteLine("Order created!");
    }

    public void ListOrders()
    {
        if (orders.Count == 0)
        {
            Console.WriteLine("No orders yet.");
            return;
        }

        foreach (var o in orders)
        {
            Console.WriteLine($"{o.Id} - {o.Product} - {o.Quantity}");
        }
    }

    private void Save()
    {
        var json = JsonSerializer.Serialize(orders, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        File.WriteAllText(filePath, json);
    }

    private void Load()
    {
        if (File.Exists(filePath))
        {
            var json = File.ReadAllText(filePath);

            if (!string.IsNullOrWhiteSpace(json))
            {
                orders = JsonSerializer.Deserialize<List<Order>>(json) ?? new();
            }
        }
    }
}