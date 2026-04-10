using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading;

public class IntegrationService
{
    private string ordersFile = "orders.json";
    private string incomingFile = "incoming.json";

    public void Run()
    {
        Console.WriteLine("Integration system running...");

        while (true)
        {
            try
            {
                if (File.Exists(ordersFile))
                {
                    var json = File.ReadAllText(ordersFile);
                    var orders = JsonSerializer.Deserialize<List<Order>>(json);

                    if (orders != null && orders.Count > 0)
                    {
                        File.WriteAllText(incomingFile,
                            JsonSerializer.Serialize(orders));

                        Console.WriteLine("Sent orders to OT ");

                        File.WriteAllText(ordersFile, "[]");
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