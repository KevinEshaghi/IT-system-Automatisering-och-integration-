class Program
{
    static void Main()
    {
        var service = new OrderService();

        while (true)
        {
            Console.WriteLine("\n--- ORDER SYSTEM ---");
            Console.WriteLine("1. Create Order");
            Console.WriteLine("2. List Orders");

            var choice = Console.ReadLine();

            if (choice == "1") service.CreateOrder();
            else if (choice == "2") service.ListOrders();
        }
    }
}