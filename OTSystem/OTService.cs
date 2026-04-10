using OTSystem;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading;

public class OTService
{
    private string file = "incoming.json";

    public void Run()
    {
        Console.WriteLine("OT System running...");

        while (true)
        {
            try
            {
                if (File.Exists(file))
                {
                    var json = File.ReadAllText(file);
                    var orders = JsonSerializer.Deserialize<List<Order>>(json);

                    if (orders != null && orders.Count > 0)
                    {
                        foreach (var o in orders)
                        {
                            Console.WriteLine($"Producing {o.Product} x{o.Quantity}");
                            Thread.Sleep(1000);
                        }

                        Console.WriteLine("Production complete ");

                        File.WriteAllText(file, "[]");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }

            Thread.Sleep(2000);
        }
    }
}